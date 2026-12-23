const buttons=document.querySelectorAll('button[data-img]')
const tr=document.documentElement.lang==='tr'
const guide=document.querySelector('.guide'),heading=guide.querySelector('h2'),copy=guide.querySelector('p')
const hints=[
 [heading.textContent,copy.textContent],
 tr?['Buzları kır','Çiçek Vadisi’nde ortadaki dört buzu kır. 11 hamlede 1.750 puana ulaş.']:['Break the ice','Clear the four frozen tiles at the center of Flower Valley. Reach 1,750 points in 11 moves.'],
 tr?['Sprout’u bul','Yıldız Zirvesi’nde dokuz Sprout topla ve altı buzlu kutuyu temizle. Hedefe ulaşmak için 15 hamlen var.']:['Find Sprout','Collect nine Sprouts and clear six frozen tiles at Star Peak. You have 15 moves to reach the target.'],
 tr?['Son adım','Son bölümde dokuz Ember topla. 16 hamlede buzları kır ve 4.100 puana ulaş.']:['One last puzzle','Match nine Embers, clear the ice and reach 4,100 points in 16 moves.']
]
buttons.forEach((button,i)=>button.addEventListener('click',()=>{
 for(const other of buttons)other.setAttribute('aria-pressed',String(other===button))
 const screen=document.getElementById('shot')
 screen.src=button.dataset.img
 screen.alt=button.innerText
 heading.textContent=hints[i][0]
 copy.textContent=hints[i][1]
}))
