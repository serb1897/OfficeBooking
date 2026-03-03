import { NgClass } from '@angular/common';
import { Component, Input, signal, effect, input } from '@angular/core';

export interface ISnackBarModel {
    isError: boolean,
    message: string,
    noOffset?: boolean
}

@Component({
    selector: 'snack-bar',
    imports: [NgClass],
    standalone: true, 
    templateUrl: './snackbar.component.html',
    styleUrls: ['./snackbar.component.css']
})
export class SnackBarComponent {

    model = input<ISnackBarModel>(); 

    showSnackBar = signal<boolean>(false);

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

}