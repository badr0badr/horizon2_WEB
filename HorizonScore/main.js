let btnclos=document.querySelector("#btnclos");
let btnclos2 = document.querySelector("#btnclos2");
let btnopn = document.querySelector("#btnopn");
btnclos.addEventListener("click", () => {
      document.documentElement.style.setProperty('--visbale', "var(--h)");
});
btnclos2.addEventListener("click", () => {
    document.documentElement.style.setProperty('--visbale', "var(--h)");
});
  btnopn.addEventListener("click", () => {
    document.documentElement.style.setProperty('--visbale', "var(--v)");
});