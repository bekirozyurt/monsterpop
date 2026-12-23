const buttons=document.querySelectorAll('button[data-img]')
for(const button of buttons)button.addEventListener('click',()=>{
 for(const other of buttons)other.setAttribute('aria-pressed',String(other===button))
 const screen=document.getElementById('shot')
 screen.src=button.dataset.img
 screen.alt=button.textContent
})
