package com.example.inventario;

import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.servlet.mvc.support.RedirectAttributes;

import org.springframework.data.domain.Sort;

@Controller
@RequestMapping("/ventas")
public class SalesController {

    private final ProductRepository productRepo;
    private final SaleRepository saleRepo;
    private final InventoryService inventoryService;

    public SalesController(ProductRepository productRepo, SaleRepository saleRepo, InventoryService inventoryService) {
        this.productRepo = productRepo;
        this.saleRepo = saleRepo;
        this.inventoryService = inventoryService;
    }

    @GetMapping
    public String form(Model model) {
        model.addAttribute("products", productRepo.findAll(Sort.by(Sort.Direction.DESC, "id")));
        return "ventas";
    }

    @PostMapping
    public String create(@RequestParam Long productId,
                         @RequestParam Integer quantity,
                         RedirectAttributes ra) {
        try {
            inventoryService.registerSale(productId, quantity);
            ra.addFlashAttribute("ok", "Venta registrada");
        } catch (Exception e) {
            ra.addFlashAttribute("err", e.getMessage());
        }
        return "redirect:/ventas";
    }

    @GetMapping("/historial")
    public String history(Model model) {
        model.addAttribute("sales", saleRepo.findAll(Sort.by(Sort.Direction.DESC, "createdAt")));
        return "historial";
    }
}
