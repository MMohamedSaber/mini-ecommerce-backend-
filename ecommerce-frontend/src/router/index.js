import { createRouter, createWebHistory } from "vue-router";
import ProductsView from "../views/ProductsView.vue";
import CreateProductView from "../views/CreateProductView.vue";
import OrderView from "../views/OrderView.vue";
import CreateOrderView from "../views/CreateOrderView.vue";

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: "/", redirect: "/products" },
    { path: "/products", component: ProductsView },
    { path: "/products/create", component: CreateProductView },
    { path: "/orders/create", component: CreateOrderView },
    { path: "/orders/:id", component: OrderView },
  ],
});

export default router;
