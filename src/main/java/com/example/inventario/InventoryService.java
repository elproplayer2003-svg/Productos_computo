package com.example.inventario;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Service
public class InventoryService {

    private final ProductRepository productRepo;
    private final SaleRepository saleRepo;

    public InventoryService(ProductRepository productRepo, SaleRepository saleRepo) {
        this.productRepo = productRepo;
        this.saleRepo = saleRepo;
    }

    @Transactional
    public Sale registerSale(Long productId, int quantity) {
        if (quantity <= 0) {
            throw new IllegalArgumentException("La cantidad debe ser mayor a 0");
        }

        Product p = productRepo.findById(productId)
                .orElseThrow(() -> new IllegalArgumentException("Producto no encontrado"));

        if (p.getStock() == null || p.getStock() < quantity) {
            throw new IllegalArgumentException("Stock insuficiente");
        }

        p.setStock(p.getStock() - quantity);
        productRepo.save(p);

        BigDecimal unit = p.getPrice();
        BigDecimal total = unit.multiply(BigDecimal.valueOf(quantity));

        Sale sale = new Sale(p, quantity, unit, total, LocalDateTime.now());
        return saleRepo.save(sale);
    }
}
