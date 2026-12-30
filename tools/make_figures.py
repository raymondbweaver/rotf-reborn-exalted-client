"""Turns the enemies' design sheets (id, type, plan, build, head, body, limbs, materials, colours, motion, special) into client/Assets/StreamingAssets/Data/Figures.tsv:
per enemy its body plan, the features the modeller knows, its colours and what glows. 
Enemies that share a picture with a described one get its design. usage: make_figures.py enemies.tsv sprites.tsv Figures.tsv (sprites.tsv: Figures.Tests ... sprites)"""
import re,sys
PLAN={'humanoid':'Human','robed':'Human','armoured':'Human','giant':'Human','construct':'Human','statue':'Human','winged':'','ghost':'','quadruped':'','elemental-fire':'','elemental-ice':'','elemental-stone':'','slime':'Slime','bird':'','insect':'','cube':'Cube','skull':'Skull','dragon':'Dragon','crystal':'','treant':'Tree','crab':'Crab','tentacled':'','serpent-with-torso':'Naga','serpent':'Snake','eye':'Eye','scorpion':'Scorpion','spider':'Spider','plant':'','fish':'','machine':'','worm':'Worm','floating-head':'','shrine':''}
# where the plan column alone does not decide: what it is when the names' rules find nothing
ELSE={'winged':'?Spirit','ghost':'?Ghost','quadruped':'?Beast','crystal':'?Crystal','elemental-fire':'?Spirit','elemental-ice':'?Crystal','elemental-stone':'?Orb','tentacled':'?Squid','floating-head':'?Skull','insect':'?Insect','bird':'?Bird','plant':'?Flower','fish':'?Worm'}
OWN={'Lizard God':'Human','Rock Bot':'Human','Ghost of Roger':'Skull','shtrs Defense System':'Skull','Monstrosity Scarab':'Spider','Oryx Insect Commander':'Human','Oryx Insect Minion':'Spider','GhostShip Rat':'Beast','Oryx Pet':'Beast','Magic Sprite':'Spirit','Swarm':'','Phylactery Bearer':'Human','Vintner of Oryx':'Human','Shield Orc Key':'Human','Rock Dragon Bat':'Bat','Hermit God Tentacle':'','Monstrosity of Oryx':'Squid','Urgle':'Slime','Sand Devil':'Spirit','Haunted Spirit':'Ghost','Fire Golem':'Human','Pentaract':'Eye'}
def has(t,*w): # a word that is not taken back by "no" or "without" just before it
    return any(re.search(r'(?<!no )(?<!without )(?<!nor )\b(%s)'%x,t) for x in w)
def first(t,pairs):
    best=None
    for name,*w in pairs:
        for x in w:
            m=re.search(r'(?<!no )(?<!without )(?<!nor )\b(%s)'%x,t)
            if m and (best is None or m.start()<best[0]): best=(m.start(),name)
    return best and best[1]
out=[]
for line in open(sys.argv[1],encoding='utf-8').read().split('\n')[1:]:
    a=line.split('\t')
    if len(a)<9: continue
    i,plan,build,head,body,limbs,mat,col=a[0],a[2],a[3].lower(),a[4].lower(),a[5].lower(),a[6].lower(),a[7].lower(),a[8]; f=[]; p=OWN.get(i,PLAN.get(plan,'')); al=head+' ; '+body+' ; '+limbs
    if p in('Human','') :
        h=first(head,[('Hood','hood','cowl'),('Crown','crown','circlet','tiara','coronet'),('Great','closed helm','full helm','great helm','visor'),('Helm','helm','helmet','skullcap'),('Nemes','nemes','headdress','head ?cloth','pharaoh'),('Turban','turban','keffiyeh'),('Tricorn','tricorn','pirate hat','captain'),('Cone','pointed hat','pointy hat','cone hat','wizard hat'),('Brim','wide.{0,12}hat','straw hat','hat'),('Band','bandana','headband','head ?scarf')])
        if h: f.append('Hat.'+h)
        elif has(head,'bald','hairless','bare head','smooth.{0,10}head'): f.append('bald')
        t=first(head,[('Skull','skull','bone face'),('Dog','wolf','jackal','dog','hound','muzzle'),('Cat','lion','tiger','cat ','leopard','panther','feline'),('Bird','beak','bird','eagle'),('Lizard','lizard','snout','fish','reptil','snake head','crocod'),('Bull','bull','bovine','minotaur'),('Orc','tusk','fang.{0,12}jaw','underbite'),('Squid','tentacle.{0,14}(mouth|face|beard)','squid','octop'),('Pumpkin','pumpkin'),('Void','no face','faceless','face in shadow','black face','empty hood','dark void','only.{0,16}eyes'),('Mask','mask','grille')])
        if t: f.append('Face.'+t)
        if has(head,'(one|single|lone).{0,22}eye') and not has(head,'one eye(patch|closed)'): f.append('oneeye')
        for w,*x in (('horns','horns?\\b','antler'),('beard','beard'),('longhair','long.{0,18}hair','ponytail','braid','flowing hair'),('mask','face scarf','covered mouth','mouth covered','scarf over')):
            if has(head,*x): f.append(w)
        d=first(body,[('Robe','robe','gown','dress','cassock','cloak to the'),('Plate','plate','armou?r','mail','cuirass','breastplate'),('Tunic','tunic','shirt','jerkin','vest','coat','jacket','leather','clothes','trousers'),('Bones','rib ?cage','ribs? show','bare ribs','skeleton'),('Bare','bare','loincloth','muscular')])
        if d: f.append('Dress.'+d)
        for w,*x in (('cape','cape','cloak'),('belly','fat','belly','round body','obese')):
            if has(body+' '+build,*x): f.append(w)
        w=first(limbs,[('Sword','sword','sabre','saber','cutlass','blade','scimitar','machete'),('Bow','bow\\b','crossbow'),('Staff','staff','stave','sceptre','scepter','cane'),('Wand','wand'),('Axe','axe','cleaver','hammer','mace','club','scythe','pick'),('Spear','spear','trident','halberd','lance','pike','polearm','javelin'),('Dagger','dagger','knife','dirk','shiv'),('Katana','katana'),('Claws','claw','fist')])
        if w: f.append('Hold.'+w)
        for w,*x in (('shield','shield'),('wings','wings?\\b'),('tail','tail\\b')):
            if has(limbs+' '+body,*x): f.append(w)
        if plan=='giant' or has(build,'huge','massive','hulking','gorilla','giant','very broad'): f.append('heavy')
        if plan in('construct','statue') or i.endswith('Golem'): f.append('steel' if has(mat,'steel','metal','iron','brass') else 'paper' if has(mat,'paper') else 'stone')
        if has(build+al,'hunch','stoop','bent'): f.append('hunched')
        if has(build,'short\\b','squat','stocky','thick','broad') and plan!='giant': f.append('stocky')
        elif has(build,'slim','slender','thin\\b','lanky','gaunt','lean\\b','narrow'): f.append('slim')
    c=re.findall(r'#([0-9A-Fa-f]{6})',col.split('glow')[0]); g=re.findall(r'glow #([0-9A-Fa-f]{6})',col)
    out.append('\t'.join([i,p or ELSE.get(plan,''),' '.join(f),','.join(c[:4]),g[0] if g and has(head,'eye') else '',str(len(out))]))
look=dict(l.split('\t') for l in open(sys.argv[2],encoding='utf-8').read().split('\n') if l); own={o.split('\t')[0]:o for o in out}; by={}
for i,o in own.items():
    if i in look: by.setdefault(look[i],o)
for i,h in look.items():
    if i not in own and h in by: out.append(i+by[h][by[h].index('\t'):])
open(sys.argv[3],'w',encoding='utf-8',newline='\n').write('\n'.join(sorted(out))+'\n'); print(len(own),'described,',len(out),'in all')
