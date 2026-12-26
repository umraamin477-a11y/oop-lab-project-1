/* ---------- Sample data (replace with fetch() calls to AlumniController) ---------- */
let students = [
  {id:1,name:"Ayesha Khan",reg:"2022-SE-14",degree:"BSc Software Eng.",year:2026,verified:true,sem:true,dues:false},
  {id:2,name:"Bilal Ahmed",reg:"2022-CS-31",degree:"BSc Computer Science",year:2026,verified:true,sem:true,dues:false},
  {id:3,name:"Hamza Raza",reg:"2022-EE-07",degree:"BSc Electrical Eng.",year:2026,verified:true,sem:true,dues:true},
  {id:4,name:"Noor Fatima",reg:"2022-SE-44",degree:"BSc Software Eng.",year:2026,verified:true,sem:false,dues:false},
  {id:5,name:"Usman Tariq",reg:"2022-CE-19",degree:"BSc Civil Eng.",year:2026,verified:false,sem:true,dues:false}
];
let alumni = [
  ["Sana Iqbal","BSc Computer Science",2022,"Accepted",24000,70],["Faizan Ali","BSc Software Eng.",2022,"Accepted",60000,68],
  ["Mehwish Noor","BSc Electrical Eng.",2023,"Accepted",8000,52],["Talha Saeed","BSc Software Eng.",2023,"Pending",0,12],
  ["Iqra Shahid","BSc Civil Eng.",2023,"Declined",0,40],["Rizwan Butt","BSc Computer Science",2024,"Pending",0,9],
  ["Zainab Malik","BSc Software Eng.",2024,"Accepted",15000,33],["Adnan Qureshi","BSc Mechanical Eng.",2024,"Expired",0,45],
  ["Hina Aslam","BSc Computer Science",2024,"Accepted",0,21],["Shahid Mir","BSc Electrical Eng.",2025,"Pending",0,5],
  ["Laiba Younas","BSc Software Eng.",2025,"Accepted",5000,18],["Danish Hussain","BSc Civil Eng.",2025,"Pending",0,34],
  ["Maryam Jamil","BSc Software Eng.",2025,"Accepted",12000,15],["Owais Chaudhry","BSc Computer Science",2025,"Declined",0,28],
  ["Kinza Rauf","BSc Mechanical Eng.",2025,"Pending",0,3]
].map((a,i)=>({id:i+1,name:a[0],degree:a[1],year:a[2],status:a[3],amount:a[4],ago:a[5]}));
const scholarships = ["General Merit Fund","Engineering Need Fund","Women in Tech Fund"];
const me = {name:"Hira Tariq",degree:"BSc Software Eng.",year:2026,status:"Pending",sent:6,total:0,supported:0,gifts:[]};
const TIERS = [["Bronze",0],["Silver",10000],["Gold",50000]];
const PKR = n => "Rs " + n.toLocaleString("en-PK");

/* ---------- State ---------- */
let role = "admin", view = "overview", chart = null;
const NAV = {
  admin:[["overview","Overview"],["graduates","Graduates"],["alumni","Alumni list"]],
  alumni:[["invitation","My invitation"],["giving","Giving dashboard"]]
};
const $ = s => document.querySelector(s);
const q = {text:"",year:"all",status:"all"};

function toast(msg){const t=$("#toast");t.textContent=msg;t.classList.add("on");clearTimeout(toast.h);toast.h=setTimeout(()=>t.classList.remove("on"),2800)}
function confirmBox(title,text,yes){$("#dlgT").textContent=title;$("#dlgP").textContent=text;$("#dlg").showModal();$("#dlgYes").onclick=()=>{$("#dlg").close();yes()}}
$("#dlgNo").onclick=()=>$("#dlg").close();

/* ---------- Routing (plain #name hashes) ---------- */
function go(v){location.hash=v}
addEventListener("hashchange",route);
function route(){
  const h=location.hash.slice(1);
  const all=Object.values(NAV).flat().map(x=>x[0]);
  if(all.includes(h)){view=h;role=NAV.admin.some(x=>x[0]===h)?"admin":"alumni"}
  else view=NAV[role][0][0];
  render();
}
document.querySelectorAll("[data-role]").forEach(b=>b.onclick=()=>{role=b.dataset.role;go(NAV[role][0][0]);route()});

/* ---------- Render ---------- */
function render(){
  document.querySelectorAll("[data-role]").forEach(b=>b.setAttribute("aria-pressed",b.dataset.role===role));
  $("#nav").innerHTML=NAV[role].map(([id,l])=>`<a href="#${id}" ${id===view?'aria-current="page"':""}>${l}</a>`).join("");
  if(chart){chart.destroy();chart=null}
  $("#main").innerHTML=({overview,graduates,alumniList,invitation,giving})[view==="alumni"?"alumniList":view]();
  if(view==="overview")drawFunnel();
  document.title=NAV[role].find(x=>x[0]===view)[1]+" | Fintech Education";
}
const funnel=()=>{const inv=alumni.length,acc=alumni.filter(a=>a.status==="Accepted").length,don=alumni.filter(a=>a.amount>0).length;return {inv,acc,don}};

function overview(){
  const f=funnel(),raised=alumni.reduce((s,a)=>s+a.amount,0),pend=alumni.filter(a=>a.status==="Pending").length;
  return `<div class="head"><div><h1>Alumni give-back overview</h1><p>See how many graduates were invited, how many joined as donors, and how much they gave back.</p></div>
  <button class="btn" data-act="remind" ${pend?"":"disabled"}>Remind ${pend} pending</button></div>
  <div class="stats">
   <div class="stat"><b>${f.inv}</b><span>Alumni invited</span></div>
   <div class="stat"><b>${Math.round(f.acc/f.inv*100)}%</b><span>Accepted the invitation</span></div>
   <div class="stat"><b>${PKR(raised)}</b><span>Given back by alumni</span></div>
   <div class="stat"><b>${f.don}</b><span>Alumni who donated</span></div></div>
  <div class="cols"><div class="panel"><h2>Invitation funnel</h2><div style="height:240px;margin-top:10px"><canvas id="fn" aria-label="Funnel chart of invited, accepted and donated alumni" role="img"></canvas></div></div>
  <div class="panel"><h2>Needs attention</h2><p>${pend} invitations are still pending.</p><p>${alumni.filter(a=>a.status==="Expired").length} invitations expired. Send a fresh one from the alumni list.</p>
  <p><a href="#graduates">${students.length} graduating students</a> are waiting for review.</p></div></div>`;
}
function drawFunnel(){
  const f=funnel();
  chart=new Chart($("#fn"),{type:"bar",data:{labels:["Invited","Accepted","Donated"],datasets:[{data:[f.inv,f.acc,f.don],backgroundColor:["#14284b","#2f7d5b","#c99a2e"],borderRadius:4}]},
  options:{indexAxis:"y",maintainAspectRatio:false,plugins:{legend:{display:false}},scales:{x:{beginAtZero:true,ticks:{precision:0}}}}});
}

function eligibility(s){const w=[];if(!s.verified)w.push("Profile not verified");if(!s.sem)w.push("Semesters incomplete");if(s.dues)w.push("Pending dues");return w}
function graduates(){
  const rows=students.map(s=>{const w=eligibility(s);return `<tr><td><b>${s.name}</b><br><small>${s.reg}</small></td><td>${s.degree}</td><td>${s.year}</td>
  <td>${w.length?`<span class="why">${w.join(", ")}</span>`:'<span class="tag ok">Eligible</span>'}</td>
  <td><button class="btn" data-act="mark" data-id="${s.id}" ${w.length?"disabled":""}>Mark as alumni</button></td></tr>`}).join("");
  return `<div class="head"><div><h1>Graduating students</h1><p>A student can become an alumnus only when verified, all semesters are complete and no dues are pending.</p></div></div>
  <div class="panel tw">${students.length?`<table><thead><tr><th>Student</th><th>Degree</th><th>Year</th><th>Eligibility</th><th></th></tr></thead><tbody>${rows}</tbody></table>`:'<div class="empty">No graduating students right now. New graduates appear here after results are uploaded.</div>'}</div>`;
}

function filtered(){return alumni.filter(a=>(q.year==="all"||a.year==q.year)&&(q.status==="all"||a.status===q.status)&&(a.name+a.degree).toLowerCase().includes(q.text.toLowerCase()))}
function alumniList(){
  const years=[...new Set(alumni.map(a=>a.year))].sort(),list=filtered();
  const opt=(arr,cur)=>arr.map(v=>`<option ${v==cur?"selected":""}>${v}</option>`).join("");
  return `<div class="head"><div><h1>Alumni list</h1><p>Search alumni, filter by year or invitation status, and export the result.</p></div>
  <button class="btn ghost" data-act="csv">Export CSV</button></div>
  <div class="tools"><input type="search" id="qs" placeholder="Search by name or degree" value="${q.text}" aria-label="Search alumni">
  <select id="qy" aria-label="Graduation year"><option value="all">All years</option>${opt(years,q.year)}</select>
  <select id="qt" aria-label="Invitation status"><option value="all">All statuses</option>${opt(["Pending","Accepted","Declined","Expired"],q.status)}</select></div>
  <div class="panel tw"><table><thead><tr><th>Name</th><th>Degree</th><th>Year</th><th>Invitation</th><th>Given back</th><th></th></tr></thead><tbody id="tb">${rows(list)}</tbody></table></div>`;
}
function rows(list){
  if(!list.length)return `<tr><td colspan="6" class="empty">No alumni match these filters. Clear the search or choose another year.</td></tr>`;
  return list.map(a=>`<tr><td><b>${a.name}</b></td><td>${a.degree}</td><td>${a.year}</td><td><span class="tag ${a.status}">${a.status}</span></td><td>${a.amount?PKR(a.amount):"-"}</td>
  <td>${a.status==="Pending"?`<button class="btn ghost" data-act="remind1" data-id="${a.id}">Remind</button>`:a.status==="Expired"?`<button class="btn ghost" data-act="resend" data-id="${a.id}">Resend</button>`:""}</td></tr>`).join("");
}

function invitation(){
  const left=Math.max(0,30-me.sent);
  if(me.status==="Accepted")return `<div class="head"><div><h1>My invitation</h1></div></div><div class="panel inv"><h2>You are now a donor</h2><p>Thank you for giving back. Your donations are recorded in the public ledger.</p><button class="btn gold" onclick="go('giving')">Open giving dashboard</button></div>`;
  if(me.status==="Declined")return `<div class="head"><div><h1>My invitation</h1></div></div><div class="panel inv"><h2>You declined this invitation</h2><p>You can change your mind any time. Ask the admin office to send a new invitation.</p></div>`;
  return `<div class="head"><div><h1>My invitation</h1></div></div><div class="panel inv"><h2>Welcome, ${me.name}. Help the next student finish their degree.</h2>
  <p>You graduated in ${me.year} with a ${me.degree}. Become a donor and fund a scholarship for a student who needs it today.</p>
  <p class="meta">This invitation expires in ${left} days.</p>
  <div class="row"><button class="btn gold" data-act="accept">Become a donor</button><button class="btn ghost" data-act="decline">Not now</button></div></div>`;
}

function giving(){
  if(me.status!=="Accepted")return `<div class="head"><div><h1>Giving dashboard</h1></div></div><div class="panel empty">Accept your invitation first to start giving. <a href="#invitation">Open invitation</a></div>`;
  const ti=TIERS.filter(t=>me.total>=t[1]).length-1,next=TIERS[ti+1],pct=next?Math.min(100,me.total/next[1]*100):100;
  const gifts=me.gifts.length?`<table><thead><tr><th>Date</th><th>Fund</th><th>Amount</th><th>Ledger hash</th></tr></thead><tbody>${me.gifts.map(g=>`<tr><td>${g.d}</td><td>${g.f}</td><td>${PKR(g.a)}</td><td><code>${g.h}</code></td></tr>`).join("")}</tbody></table>`:'<div class="empty">No donations yet. Your first gift will appear here with its ledger hash.</div>';
  return `<div class="head"><div><h1>Giving dashboard</h1><p>Every gift is added to the hash-linked ledger so you can trace it.</p></div></div>
  <div class="stats"><div class="stat"><b>${PKR(me.total)}</b><span>Total donated</span></div><div class="stat"><b>${me.supported}</b><span>Students supported</span></div><div class="stat"><b>${TIERS[Math.max(ti,0)][0]}</b><span>Current tier</span></div></div>
  <div class="cols"><div class="panel"><h2>Make a donation</h2><form class="give" id="gf">
   <label>Amount (PKR)<input type="number" id="amt" min="500" step="500" value="5000" required></label>
   <label>Scholarship<select id="sch">${scholarships.map(s=>`<option>${s}</option>`).join("")}</select></label>
   <label class="chk"><input type="checkbox" id="pif"> Pay it forward: fund the scholarship I once received</label>
   <button class="btn gold" type="submit">Donate (simulated)</button></form></div>
  <div class="panel"><h2>${next?`Next tier: ${next[0]}`:"Top tier reached"}</h2><div class="bar"><i style="width:${pct}%"></i></div>
  <small>${next?`${PKR(next[1]-me.total)} more to reach ${next[0]}`:"Thank you for leading by example."}</small></div></div>
  <div class="panel tw" style="margin-top:14px"><h2 style="margin-bottom:8px">Your donations</h2>${gifts}</div>`;
}

/* ---------- Events ---------- */
document.addEventListener("click",e=>{
  const b=e.target.closest("[data-act]");if(!b)return;
  const id=+b.dataset.id,act=b.dataset.act;
  if(act==="mark"){const s=students.find(x=>x.id===id);
    confirmBox("Mark "+s.name+" as alumni?","This creates an alumni record and sends a 30-day donor invitation.",()=>{
      students=students.filter(x=>x.id!==id);alumni.push({id:alumni.length+1,name:s.name,degree:s.degree,year:s.year,status:"Pending",amount:0,ago:0});render();toast(s.name+" is now an alumnus. Invitation sent.")})}
  if(act==="remind"){const n=alumni.filter(a=>a.status==="Pending").length;toast("Reminder sent to "+n+" alumni")}
  if(act==="remind1")toast("Reminder sent to "+alumni.find(a=>a.id===id).name);
  if(act==="resend"){const a=alumni.find(x=>x.id===id);a.status="Pending";a.ago=0;render();toast("New invitation sent to "+a.name)}
  if(act==="csv")exportCsv();
  if(act==="accept"){me.status="Accepted";render();toast("You are now a donor. Welcome!")}
  if(act==="decline")confirmBox("Decline this invitation?","You can ask the admin office for a new one later.",()=>{me.status="Declined";render()});
});
document.addEventListener("input",e=>{
  if(e.target.id==="qs"){q.text=e.target.value;$("#tb").innerHTML=rows(filtered())}
});
document.addEventListener("change",e=>{
  if(e.target.id==="qy"){q.year=e.target.value;render()}
  if(e.target.id==="qt"){q.status=e.target.value;render()}
});
document.addEventListener("submit",async e=>{
  if(e.target.id!=="gf")return;e.preventDefault();
  const a=+$("#amt").value,f=$("#pif").checked?"Pay it forward: "+$("#sch").value:$("#sch").value;
  const prev=me.gifts.length?me.gifts[0].h:"genesis",h=await sha(prev+a+Date.now());
  me.gifts.unshift({d:new Date().toLocaleDateString("en-GB"),f,a,h:h.slice(0,12)+"..."});
  me.total+=a;me.supported=Math.max(1,Math.floor(me.total/5000));render();toast("Donation recorded in the ledger");
});
async function sha(t){try{const b=await crypto.subtle.digest("SHA-256",new TextEncoder().encode(t));return [...new Uint8Array(b)].map(x=>x.toString(16).padStart(2,"0")).join("")}catch{return Math.random().toString(16).slice(2).padEnd(24,"0")}}
function exportCsv(){
  const l=filtered(),csv=["Name,Degree,Year,Status,Donated"].concat(l.map(a=>[a.name,a.degree,a.year,a.status,a.amount].map(v=>`"${v}"`).join(","))).join("\n");
  const u=URL.createObjectURL(new Blob([csv],{type:"text/csv"})),a=document.createElement("a");a.href=u;a.download="alumni.csv";a.click();URL.revokeObjectURL(u);toast("Exported "+l.length+" alumni");
}
route();
