package com.example.inventario;

import jakarta.validation.Valid;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.validation.BindingResult;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.servlet.mvc.support.RedirectAttributes;

import org.springframework.data.domain.Sort;

@Controller
@RequestMapping("/productos")
public class ProductController {

    private final ProductRepository productRepo;

    public ProductController(ProductRepository productRepo) {
        this.productRepo = productRepo;
    }

    @GetMapping
    public String list(Model model) {
        model.addAttribute("products", productRepo.findAll(Sort.by(Sort.Direction.DESC, "id")));
        model.addAttribute("product", new Product());
        return "productos";
    }

    @PostMapping
    public String create(@Valid @ModelAttribute("product") Product product,
                         BindingResult br,
                         RedirectAttributes ra,
                         Model model) {
        if (br.hasErrors()) {
            model.addAttribute("products", productRepo.findAll(Sort.by(Sort.Direction.DESC, "id")));
            return "productos";
        }
        productRepo.save(product);
        ra.addFlashAttribute("ok", "Producto guardado");
        return "redirect:/productos";
    }

    @PostMapping("/{id}/delete")
    public String delete(@PathVariable Long id, RedirectAttributes ra) {
        productRepo.deleteById(id);
        ra.addFlashAttribute("ok", "Producto eliminado");
        return "redirect:/productos";
    }

    @GetMapping("/{id}/edit")
    public String edit(@PathVariable Long id, Model model) {
        Product p = productRepo.findById(id).orElseThrow();
        model.addAttribute("products", productRepo.findAll(Sort.by(Sort.Direction.DESC, "id")));
        model.addAttribute("editMode", true);
        model.addAttribute("product", p);
        return "productos";
    }

    @PostMapping("/{id}/update")
    public String update(@PathVariable Long id,
                         @Valid @ModelAttribute("product") Product product,
                         BindingResult br,
                         RedirectAttributes ra,
                         Model model) {
        if (br.hasErrors()) {
            model.addAttribute("products", productRepo.findAll(Sort.by(Sort.Direction.DESC, "id")));
            model.addAttribute("editMode", true);
            return "productos";
        }
        product.setId(id);
        productRepo.save(product);
        ra.addFlashAttribute("ok", "Producto actualizado");
        return "redirect:/productos";
    }
}
