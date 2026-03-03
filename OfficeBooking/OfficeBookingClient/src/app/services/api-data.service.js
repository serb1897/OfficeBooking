var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import { Injectable } from '@angular/core';
import { HttpHeaders } from '@angular/common/http';
let ApiDataService = class ApiDataService {
    http;
    defaultHeaders;
    constructor(http) {
        this.http = http;
        this.defaultHeaders = new HttpHeaders({
            'Content-Type': 'application/json',
            'Accept': 'application/json',
            'Access-Control-Allow-Origin': '*',
            'Access-Control-Allow-Methods': 'GET, POST, PATCH, PUT, DELETE, OPTIONS',
            'Access-Control-Allow-Headers': 'Origin, Content-Type, X-Auth-Token'
        });
    }
    Post(url, body) {
        return this.http.post(url, body, {
            headers: this.defaultHeaders,
            withCredentials: false
        });
    }
    Get(url) {
        return this.http.get(url, {
            headers: this.defaultHeaders,
            withCredentials: false
        });
    }
    Patch(url, body) {
        return this.http.patch(url, body, {
            headers: this.defaultHeaders,
            withCredentials: false
        });
    }
    Put(url, body) {
        return this.http.put(url, body, {
            headers: this.defaultHeaders,
            withCredentials: false
        });
    }
    Delete(url) {
        return this.http.delete(url, {
            headers: this.defaultHeaders,
            withCredentials: false
        });
    }
};
ApiDataService = __decorate([
    Injectable()
], ApiDataService);
export { ApiDataService };
//# sourceMappingURL=api-data.service.js.map