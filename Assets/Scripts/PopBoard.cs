using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public sealed class PopLevel
{
    public int id, n, types, turns, goal, target, quota;
    public int[] ice;
    public static readonly string[] Names = { "Pip","Miso","Sprout","Frost","Ember","Boo" };
    public static readonly int[] Points = {10,15,20,30,50,40};
    public static PopLevel[] Parse(string text)
    {
        var rows = text.Trim().Split('\n').Skip(1);
        return rows.Select(row => {
            var a = row.Trim().Split(',');
            int n = int.Parse(a[1]);
            return new PopLevel {
                id=int.Parse(a[0]), n=n, types=a[2].Split(' ').Length, turns=int.Parse(a[3]),
                goal=int.Parse(a[4]), target=Array.IndexOf(Names,a[5]), quota=int.Parse(a[6]),
                ice=a[7]=="-" ? Array.Empty<int>() : a[7].Split(' ').Select(v=>(v[1]-'1')*n+v[0]-'A').ToArray()
            };
        }).ToArray();
    }
}

[Serializable]
public sealed class PopBoard
{
    public int id, left, score, got;
    public uint seed;
    public int[] tiles;
    public bool[] ice;
    [NonSerialized] public PopLevel level;
    public int N => level.n;
    public int IceLeft => Array.IndexOf(ice,true)<0 ? 0 : ice.Count(x=>x);
    public bool Won => score>=level.goal && got>=level.quota && IceLeft==0;
    public bool Done => left==0 || Won;

    public sealed class Wave
    {
        public int[] before, after, falls, hit;
        public int voiceMask;
        public int gain, chain, score, got;
        public bool[] ice;
    }

    public PopBoard(PopLevel l,uint initial)
    {
        level=l; id=l.id; seed=initial; left=l.turns;
        ice=new bool[N*N];
        foreach(int i in level.ice)ice[i]=true;
        tiles=new int[N*N];
        if(id==1)tiles="1201321310032302102313021".Select(c=>c-'0').ToArray();
        else Fill();
    }
    int Rand(int limit)
    {
        seed=unchecked(seed*1664525u+1013904223u);
        return (int)(((ulong)seed*(uint)limit)>>32);
    }
    void Fill()
    {
        do {
            for(int i=0;i<tiles.Length;i++){
                int v;
                do { v=Rand(level.types); } while(
                    (i%N>=2 && tiles[i-1]==v && tiles[i-2]==v) ||
                    (i>=2*N && tiles[i-N]==v && tiles[i-2*N]==v));
                tiles[i]=v;
            }
        } while(Moves().Take(2).Count()<2);
    }
    void Swap(int a,int b) { int t=tiles[a];tiles[a]=tiles[b];tiles[b]=t; }
    public bool Near(int a,int b) => a>=0 && b>=0 && a<tiles.Length && b<tiles.Length &&
        Math.Abs(a%N-b%N)+Math.Abs(a/N-b/N)==1;

    public int[] Scan() => Scan(out _);
    int[] Scan(out int voiceMask)
    {
        voiceMask=0;
        var hit=new HashSet<int>();
        for(int l=0;l<N;l++)for(int dir=0;dir<2;dir++){
            int start=dir==0?l*N:l, step=dir==0?1:N;
            for(int i=0,j;i<=N-3;i=j){
                j=i+1;
                while(j<N && tiles[start+step*i]==tiles[start+step*j])j++;
                if(j-i<3)continue;
                // A five-match also clears bystanders. Only the matching species speaks.
                voiceMask |= 1 << tiles[start+step*i];
                bool all=j-i>=5;
                for(int k=all?0:i;k<(all?N:j);k++)hit.Add(start+step*k);
            }
        }
        return hit.ToArray();
    }
    public bool Legal(int a,int b)
    {
        if(!Near(a,b)||tiles[a]==tiles[b])return false;
        Swap(a,b);
        bool yes=Scan().Length!=0;
        Swap(a,b);
        return yes;
    }
    IEnumerable<(int a,int b)> Moves()
    {
        for(int i=0;i<tiles.Length;i++){
            if(Legal(i,i+1))yield return (i,i+1);
            if(Legal(i,i+N))yield return (i,i+N);
        }
    }
    bool Touches(int j,int[] hit)
    {
        foreach(int i in hit)if(i==j||Near(i,j))return true;
        return false;
    }
    public (int a,int b) Hint()
    {
        int max=-1;
        var result=(-1,-1);
        foreach(var p in Moves()){
            Swap(p.a,p.b);
            var hit=Scan();
            int value=0,target=0;
            foreach(int i in hit){
                value+=PopLevel.Points[tiles[i]];
                if(tiles[i]==level.target)target++;
            }
            value+=1000*Math.Min(target,Math.Max(0,level.quota-got));
            foreach(int j in level.ice)if(ice[j]&&Touches(j,hit))value+=100000;
            if(value>max){max=value;result=p;}
            Swap(p.a,p.b);
        }
        return result;
    }
    public bool Regroup()
    {
        if(Moves().Any())return false;
        for(int a=0;a<64;a++){
            for(int i=tiles.Length-1;i>0;i--)Swap(i,Rand(i+1));
            if(Scan().Length==0 && Moves().Any())return true;
        }
        Fill();
        return true;
    }
    int[] Drop(int[] hit)
    {
        var falls=new int[tiles.Length];
        foreach(int i in hit)tiles[i]=-1;
        for(int x=0;x<N;x++){
            int dest=tiles.Length-N+x;
            for(int i=dest;i>=0;i-=N)if(tiles[i]>=0){
                tiles[dest]=tiles[i];falls[dest]=(dest-i)/N;
                dest-=N;
            }
            int count=(dest-x)/N+1;
            for(;dest>=0;dest-=N){
                tiles[dest]=Rand(level.types);falls[dest]=count;
            }
        }
        return falls;
    }
    // Complete the transaction before presenting its animation, so a backgrounded
    // phone can restore a stable board even in the middle of a cascade.
    public List<Wave> Play(int a,int b,out bool shuffled)
    {
        shuffled=false;
        if(Done||!Legal(a,b))return null;
        Swap(a,b);
        left--;
        var waves=new List<Wave>();
        for(var hit=Scan(out int mask);hit.Length>0;hit=Scan(out mask)){
            int chain=waves.Count+1,gain=0;
            foreach(int i in hit){
                gain+=PopLevel.Points[tiles[i]]*Math.Min(chain,3);
                if(tiles[i]==level.target)got++;
            }
            foreach(int j in level.ice)if(ice[j]&&Touches(j,hit))ice[j]=false;
            score+=gain;
            var wave=new Wave{voiceMask=mask,before=(int[])tiles.Clone(),hit=hit,gain=gain,chain=chain,score=score,got=got,ice=(bool[])ice.Clone()};
            wave.falls=Drop(hit);wave.after=(int[])tiles.Clone();
            waves.Add(wave);
        }
        shuffled=!Done&&Regroup();
        return waves;
    }
}
