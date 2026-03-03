var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import { NgClass } from '@angular/common';
import { Component, signal, effect, input } from '@angular/core';
let SnackBarComponent = class SnackBarComponent {
    model = input();
    showSnackBar = signal(false);
    constructor() {
        effect(() => {
            const m = this.model();
            if (m && m.message) {
                this.showMessage();
            }
        });
    }
    showMessage() {
        this.showSnackBar.set(true);
        var e = document.getElementsByClassName("layout");
        e.length > 0 && e[0].scrollIntoView({
            behavior: "smooth",
            block: "end"
        });
        window.setTimeout(() => {
            this.showSnackBar.set(false);
        }, 5000);
    }
};
SnackBarComponent = __decorate([
    Component({
        selector: 'snack-bar',
        imports: [NgClass],
        standalone: true,
        templateUrl: './snackbar.component.html',
        styleUrls: ['./snackbar.component.css']
    })
], SnackBarComponent);
export { SnackBarComponent };
//# sourceMappingURL=snackbar.component.js.map