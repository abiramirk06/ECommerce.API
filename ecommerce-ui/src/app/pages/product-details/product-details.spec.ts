
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { of } from 'rxjs';

import { ProductDetails } from './product-details';
import { ProductService } from '../../services/product.service';

describe('ProductDetails', () => {
  let component: ProductDetails;
  let fixture: ComponentFixture<ProductDetails>;

  const mockProduct = {
    productId: 1,
    productName: 'Test Product',
    description: 'Test description',
    price: 100,
    categoryId: 1,
    categoryName: 'Test Category'
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductDetails],
      providers: [
        provideRouter([]),
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              paramMap: convertToParamMap({ id: '1' })
            }
          }
        },
        {
          provide: ProductService,
          useValue: {
            getProductById: () => of(mockProduct)
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductDetails);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load the requested product', () => {
    expect(component.product).toEqual(mockProduct);
    expect(component.loading).toBe(false);
  });
});
