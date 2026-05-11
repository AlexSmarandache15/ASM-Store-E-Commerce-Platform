import { provideRouter, Router } from "@angular/router";
import { provideHttpClient } from "@angular/common/http";
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { OrderConfirmationComponent } from './order-confirmation';

describe('OrderConfirmationComponent', () => {
  let component: OrderConfirmationComponent;
  let fixture: ComponentFixture<OrderConfirmationComponent>;
  let router: Router;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderConfirmationComponent],
      providers: [provideRouter([]), provideHttpClient()]
    }).compileComponents();

    fixture = TestBed.createComponent(OrderConfirmationComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
  });

  it('should create with no order initially', () => {
    fixture.detectChanges();
    expect(component).toBeTruthy();
    expect(component.order()).toBeNull();
  });

  it('should load order from router navigation state', () => {
    vi.spyOn(router, 'getCurrentNavigation').mockReturnValue({
      extras: { state: { order: { id: 999, totalAmount: 1500 } } }
    } as any);
    
    fixture.detectChanges(); // triggers ngOnInit
    expect(component.order()?.id).toBe(999);
    expect(component.order()?.totalAmount).toBe(1500);
  });
});
