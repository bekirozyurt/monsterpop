const buttons=document.querySelectorAll('button[data-img]')
const tr=document.documentElement.lang==='tr'
const guide=document.querySelector('.guide'),heading=guide.querySelector('h2'),copy=guide.querySelector('p')
const hints=[
 [heading.textContent,copy.textContent],
 tr?['Çiçekleri topla','Çiçekli kutuda eşleştir. Üzerinde 2 yazan buzları kırmak için iki kez yanlarında patlama yap.']:['Pick the flowers','Match on a flower tile to pick it. Break thick ice marked with a 2 by making two matches next to it.'],
 tr?['Yıldızları indir','Yıldızların altında eşleşmeler yaparak onları en alta indir. Sekiz Rex topla.']:['Bring down the stars','Match below the stars to bring them to the bottom row. Collect eight Rex monsters.'],
 tr?['Zirvede son sınav','İki hamle boyunca sarmaşıkları temizlemezsen yayılırlar. Fitil yanınca bombayla 3×3 alanı temizle.']:['The final climb','Vines spread after two moves without cutting any. Use a fully charged blast to clear a 3×3 area.']
]
buttons.forEach((button,i)=>button.addEventListener('click',()=>{
 for(const other of buttons)other.setAttribute('aria-pressed',String(other===button))
 const screen=document.getElementById('shot')
 screen.src=button.dataset.img
 screen.alt=button.innerText
 heading.textContent=hints[i][0]
 copy.textContent=hints[i][1]
}))
