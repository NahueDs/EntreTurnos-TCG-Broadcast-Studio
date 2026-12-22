'use strict';
function buildVisualEvent(before,after,command,getCard,now=Date.now()){
 if(!['evolve','knockout','remove'].includes(command.type))return null;
 let location;for(let p=0;p<2;p++){const player=before.players[p];if(player.active?.instanceId===command.payload?.instanceId)location={player:p,zone:'active',index:null,instance:player.active};for(let n=0;n<8;n++)if(player.bench[n]?.instanceId===command.payload?.instanceId)location={player:p,zone:'bench',index:n,instance:player.bench[n]};}
 if(!location)return null;
 const old=getCard(location.instance.cardId);let cardId=location.instance.cardId;if(command.type==='evolve')cardId=command.payload.cardId;const card=getCard(cardId);
 return {eventId:command.commandId,matchId:after.matchId,revision:after.revision,type:command.type,player:location.player,zone:location.zone,index:location.index,instanceId:location.instance.instanceId,cardId,fromCardId:location.instance.cardId,name:card?.name||cardId,fromName:old?.name||location.instance.cardId,image:old?.localImage||'/placeholder.svg',at:now};
}
module.exports={buildVisualEvent};
