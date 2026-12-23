export function page(lang){
 const tr=lang==='tr', t=(a,b)=>tr?a:b
 const support='/pop.html#'+lang,privacy='/pop.html#privacy-'+lang
 const shots=[[1,'Güneşli Kıyı','Sunny Shore'],[46,'Çiçek Vadisi','Flower Valley'],[71,'Ay Işığı Koyu','Moonlight Bay'],[120,'Yıldız Zirvesi','Star Peak']]
 const headline=t('Üçünü eşleştir, hepsini patlat!','Match three, pop them all!')
 return `<!doctype html><html lang="${lang}"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
 <title>Monster Pop · ${t('Üçlü Eşleştirme','Match Three')}</title><meta name="description" content="${headline} ${t('4 ada, 12 canavar ve 120 bölüm.','4 islands, 12 monsters and 120 puzzles.')}">
 <meta property="og:image" content="https://monsterpop.kirbay.com/cover.webp"><meta name="theme-color" content="#157fd8">
 <link rel="icon" href="/icon.png"><link rel="stylesheet" href="/site.css?v=120b2"><script defer src="/site.js?v=120b2"></script></head>
 <body><div class="sky"><header><a class="brand" href="/${lang}/"><img width="46" height="46" alt="" src="/icon.png"> Monster Pop</a>
 <nav><a href="#play">${t('Nasıl oynanır?','How to play')}</a><a href="${support}">${t('Destek','Support')}</a><a class="lang" href="/${tr?'en':'tr'}/">${tr?'EN':'TR'}</a></nav></header>
 <main><section class="hero"><div class="intro"><h1><img src="/logo.webp" alt="Monster Pop" width="920" height="475"></h1>
 <h2>${headline}</h2><p>${t('Frost ve arkadaşlarıyla dört adayı gez. 120 bölümde buzları kır, çiçekleri topla, yıldızları indir ve sarmaşıkları durdur.','Explore four islands with Frost and friends. Break ice, gather flowers, bring down stars and stop the vines in 120 puzzles.')}</p>
 <a class="cta" href="#play">${t('Oyunu keşfet','Explore the game')} <span>↓</span></a><small>${t('Yakında App Store ve Google Play’de','Coming soon to the App Store and Google Play')}</small></div>
 <div class="scene" aria-hidden="true"><img class="isle" src="/island.webp" alt=""><img class="pip" src="/Pip.webp" alt=""><img class="frost" src="/hero.webp" alt=""><img class="sprout" src="/Sprout.webp" alt=""><b>✦</b><b>✦</b><b>✦</b></div></section></main></div>
 <section id="play"><div class="phone"><img id="shot" src="/game1.webp" alt="${t('Oyun ekranı','Game screen')}" width="600" height="1304"></div><div class="guide">
 <strong>${t('NASIL OYNANIR?','HOW TO PLAY')}</strong><h2>${t('İlk hamle sende','Make the first move')}</h2>
 <p>${t('İkinci sıradaki mavi Frost’u bir kare aşağı kaydır. Yan yana ya da alt alta üç aynı canavar patlar.','Slide the blue Frost in the second row down one square. Line up three matching monsters across or down to pop them.')}</p>
 <p>${t('Beşli eşleşmeyle bütün bir sırayı temizle. Buzları kırmak için hemen yanlarında eşleştir.','Match five to clear a whole row or column. Make matches next to ice to break it.')}</p>
 <div class="tabs">${shots.map(([n,a,b],i)=>`<button aria-pressed="${!i}" data-img="/game${n}.webp"><span>${n}</span>${t(a,b)}</button>`).join('')}</div></div></section>
 <section class="cast"><h2>${t('On iki küçük canavar','Twelve little monsters')}</h2><div>${['Pip','Miso','Sprout','Frost','Ember','Boo','Merlin','Clover','Fin','Rex','Kuro','Pico'].map(name=>`<figure><img loading="lazy" src="/${name}.webp" alt=""><figcaption>${name}</figcaption></figure>`).join('')}</div></section>
 <footer><span>© 2026 Fırat Kırbay</span><a href="${support}">${t('Destek','Support')}</a><a href="${privacy}">${t('Gizlilik','Privacy')}</a><a href="/credits.txt">${t('Künye','Credits')}</a></footer></body></html>`
}
