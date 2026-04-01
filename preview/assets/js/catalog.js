async function loadCatalog(){
  const grid = document.getElementById("catalogGrid");
  const response = await fetch("./data/catalog.json");
  const items = await response.json();

  const render = (category = "all") => {
    grid.innerHTML = "";
    const filtered = category === "all" ? items : items.filter(item => item.category === category);
    filtered.forEach(item => {
      const card = document.createElement("article");
      card.className = "bike-card";
      card.dataset.category = item.category;
      card.innerHTML = `
        <img src="${item.image}" alt="${item.title}">
        <div class="bike-card-body">
          <h3>${item.title}</h3>
          <p>${item.description}</p>
          <div class="bike-meta">${item.year} · ${item.engine} см³ · ${item.power} л.с.</div>
          <div class="bike-footer">
            <strong>${item.price}</strong>
            <a class="btn btn-small" href="./details.html">Подробнее</a>
          </div>
        </div>`;
      grid.appendChild(card);
    });
  };

  render("all");
  document.querySelectorAll("[data-filter]").forEach(button => {
    button.addEventListener("click", () => {
      document.querySelectorAll("[data-filter]").forEach(item => item.classList.remove("is-active"));
      button.classList.add("is-active");
      render(button.dataset.filter);
    });
  });
}
document.addEventListener("DOMContentLoaded", loadCatalog);
