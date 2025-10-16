import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MySecondPackage } from './my-second-package';

describe('MySecondPackage', () => {
  let component: MySecondPackage;
  let fixture: ComponentFixture<MySecondPackage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MySecondPackage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MySecondPackage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
