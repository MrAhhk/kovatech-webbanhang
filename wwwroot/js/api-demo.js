const state = {
  page: 1,
  pageSize: 6,
  keyword: "",
  categoryId: ""
};

const formatVnd = (v) => new Intl.NumberFormat("vi-VN").format(v) + " đ";

async function loadCategories() {
  const select = document.getElementById("apiCategory");
  if (!select) return;
  const res = await fetch("/api/categories");
  if (!res.ok) return;
  const categories = await res.json();
  select.innerHTML = `<option value="">-- Tất cả danh mục --</option>` +
    categories.map(c => `<option value="${c.id}">${c.name} (${c.productCount})</option>`).join("");
}

async function loadProducts() {
  const grid = document.getElementById("apiProductGrid");
  const pager = document.getElementById("apiPagination");
  const status = document.getElementById("apiStatus");
  if (!grid) return;

  const params = new URLSearchParams({
    page: String(state.page),
    pageSize: String(state.pageSize)
  });
  if (state.keyword) params.set("keyword", state.keyword);
  if (state.categoryId) params.set("categoryId", state.categoryId);

  const res = await fetch(`/api/products?${params.toString()}`);
  if (!res.ok) {
    if (status) status.textContent = "Lỗi tải dữ liệu từ API";
    return;
  }

  const data = await res.json();
  if (status) status.textContent = `Tổng ${data.totalItems} sản phẩm · Trang ${data.page}/${data.totalPages}`;

  if (data.items.length === 0) {
    grid.innerHTML = `<div class="col-12"><div class="alert alert-secondary">Không có sản phẩm phù hợp</div></div>`;
  } else {
    grid.innerHTML = data.items.map(p => `
      <div class="col">
        <article class="card h-100 border">
          <img src="${p.imageUrl || "/images/no-image.png"}" class="card-img-top" alt="${p.name}" style="aspect-ratio:3/2;object-fit:cover;">
          <div class="card-body d-flex flex-column">
            <span class="small text-muted">${p.categoryName || ""}</span>
            <h3 class="h6 mt-1">${p.name}</h3>
            <p class="small text-secondary flex-grow-1">${p.description || ""}</p>
            <div class="d-flex justify-content-between align-items-center mt-2">
              <span class="price-tag">${formatVnd(p.price)}</span>
              <a href="/Home/Details/${p.id}" class="btn btn-sm btn-outline-primary">Chi tiết</a>
            </div>
          </div>
        </article>
      </div>
    `).join("");
  }

  if (pager) {
    let html = "";
    for (let i = 1; i <= data.totalPages; i++) {
      html += `<li class="page-item ${i === data.page ? "active" : ""}">
        <button class="page-link" type="button" data-page="${i}">${i}</button>
      </li>`;
    }
    pager.innerHTML = html;
    pager.querySelectorAll("button[data-page]").forEach(btn => {
      btn.addEventListener("click", () => {
        state.page = Number(btn.dataset.page);
        loadProducts();
      });
    });
  }
}

document.addEventListener("DOMContentLoaded", () => {
  loadCategories();
  loadProducts();

  const search = document.getElementById("apiSearch");
  const cat = document.getElementById("apiCategory");

  search?.addEventListener("input", () => {
    state.keyword = search.value.trim();
    state.page = 1;
    loadProducts();
  });

  cat?.addEventListener("change", () => {
    state.categoryId = cat.value;
    state.page = 1;
    loadProducts();
  });
});
