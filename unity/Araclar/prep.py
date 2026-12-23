s=open('/home/user/sagdan-kaynak/index.html',encoding='utf8').read()
names="B,chunkGeo,chG,hor,hm,gant,eds,ads,rmG,cayG,simG,wrG,ringG,mus,HEL,SPK,chG2,triG,guG,vpG,KAR,motoWheel,motoCar,makeRig,bakeRig,rigPose,carGeo,veh,mkVar,VAR,CARS,BODY,MOB,dk,PH,PHd,walkG,zoneAt,ZN,UPN,UPC,COLS,KG,TY,TM,Q,pOpt,D,P,G,T3,ctxTex,fit,txt,MIS,SHOP,buildCock,cS"
a='window.SK={POL'
assert s.count(a)==1
s=s.replace(a,'window.SX={'+names+',get ck(){return ck},get pv(){return pv},get pWheels(){return pWheels},get pRig(){return pRig}};'+a)
open('/tmp/w/game.html','w',encoding='utf8').write(s)
