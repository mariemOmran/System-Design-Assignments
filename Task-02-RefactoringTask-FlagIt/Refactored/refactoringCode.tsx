// ============================================================================
//  LEGACY CHECKOUT MODULE
//  This code is running in production and customers are paying through it.
//  TASK: Refactor it. Behavior (including outputs and side effects) must not change.
//  If you think something is a BUG, do NOT silently fix it. Flag it.
// ============================================================================
const _discount2Percentage = 0.02;
const _discount5Percentage = 0.05;
const _minYearsRequiredDiscount= 5;
const _minTotalRequiredDiscount= 500;
const _discount10Percentage= 0.1;
const _discount30Percentage= 0.3; 
const _blackFridayMonth = 10;
const _discountBlackFriday=50;
const _taxEg=0.14;
const _taxSA=0.15;
const _taxAE=0.05;
const _overWeight=10;
const _costForWrappedGift = 25;
const _pointPercentage=10;
const _confirmationOrder="Order confirmed";

const isThisFirstOrder = (couponCode:string, customerOrdersLength:number)=>couponCode == CouponsEnum.WELCOME10 && customerOrdersLength == 0;
 const  isWeAreInNovMonth = (couponCode:string)=>couponCode == CouponsEnum.BLACKFRIDAY && new Date().getMonth() == _blackFridayMonth;
 const  isThereACoupon = (couponCode:string|null)=>couponCode != null && couponCode != "";
//Primitive Obsession
  
type Item = {
  sku: string;
  name: string;
  price: number;
  qty: number;
  category: categoriesEnum; // "electronics" | "books" | "other"
};
type TotalOrderProps={
totalItems:number,
discount:number,
coupon:number,
shipping:number,
weight:number,
giftWrap:boolean,
tax:number
}
enum CustomerTypeEnum {
  Regular =0,
  Gold=1,
  Platinum=2,
  Employee=3,
}
enum CouponsEnum {
  WELCOME10 ="WELCOME10",
  BLACKFRIDAY="BLACKFRIDAY"
}
enum CitiesEnum {
  Cairo="Cairo",
  Giza="Giza"
}
enum CountriesEnum {
  AE="AE",
  SA="SA",
  EG="EG"
}
enum categoriesEnum{
  Electronics="electronics",
  Books="books"
}
export class Customer {
  public name: string;
  //Primitive Obsession
  public type: CustomerTypeEnum; // "regular" | "gold" | "platinum" | "employee"
  public email: string;
  public street: string;
  public city: CitiesEnum;
  public country: CountriesEnum;
  public zip: string;
  public joinedYear: number;
  public orders: any[] = [];
  public points: number = 0;

  // here we can preserve whole object 
  // we should pass customer object to constructor instead of passing each property separately
  constructor(
    name: string,
    type: CustomerTypeEnum,
    email: string,
    street: string,
    city: CitiesEnum,
    country: CountriesEnum,
    zip: string,
    joinedYear: number
  ) {
    this.name = name;
    this.type = type;
    this.email = email;
    this.street = street;
    this.city = city;
    this.country = country;
    this.zip = zip;
    this.joinedYear = joinedYear;
  }
}
// Introduce parameter object
//1- create new class and make its properties immutable
class orderProcessObj{
   readonly customer: Customer | null
   readonly items: Item[]
    readonly couponCode: string
    readonly express: boolean
    readonly giftWrap: boolean
    readonly isTest: boolean 
    
     constructor(
        customer: Customer, 
        items: Item[],
     couponCode: string,
     express: boolean,
     giftWrap: boolean,
     isTest: boolean){
            this.customer = customer
            this.items = items
            this.couponCode = couponCode
            this.express = express
            this.giftWrap = giftWrap
            this.isTest = isTest
        } 
}
export class OrderProcessor {
  public log: string[] = [];
// we should Introduce parameter object

  process(
   orderProcess: orderProcessObj
  ): number {
const validationResult = this.validateOrder(orderProcess)  ;

if (validationResult !== 0 
  //this line isn't important i left it because typescript gives me 
  //an error because it cann't sure from customer if the condition 
  //doesn't exist in the same method
  || orderProcess.customer === null
) {
    return validationResult;
}
        let totalItems = this.calcTotalOfItems(orderProcess?.items);
        
        let discount = this.calcDiscountBasedOnCustomerType(orderProcess?.customer,totalItems);

        let coupon = this.calcCoupons(orderProcess.couponCode,totalItems,orderProcess.customer);
        
        
        let shipping = this.canGetFreeShipping(totalItems,orderProcess.customer.type) ? 0
          :this.calcShipping(orderProcess.customer.country,orderProcess.customer.city,orderProcess.express);
       
        let weight =  this.calcWeight(orderProcess.items);
       
        let tax = this.calcTax(orderProcess.customer.country,totalItems);

        let totalOrderProps:TotalOrderProps = {totalItems,tax, discount, coupon, shipping,weight,giftWrap:orderProcess.giftWrap}

        let total = this.calcTotalOrder(totalOrderProps);

        if (!orderProcess.isTest) {
          this.ConfirmOrder(orderProcess.customer,total,orderProcess.items);
          }

        return total;
       
    
  }
  isCustomerNull(customer: Customer | null): boolean {
    return customer === null;
  }
  isItemsEmpty(items: Item[]): boolean {
    return items.length === 0;
  }
  validateOrder(orderProcess: orderProcessObj): number {
   if(this.isCustomerNull(orderProcess.customer ))  {
            this.log.push("No customer");
            return -2;  
    }
    if(this.isItemsEmpty(orderProcess.items))  {
           this.log.push("No items");
            return -1; 
    }
    return 0;
  }
  calcTotalOfItems(items:Item[]):number{
    let total = 0;
    for (const i of items) {
          total = total + i.price * i.qty;
        }
        return total;
  }
  calcDiscountBasedOnCustomerType(customer:Customer,totalOfItems:number):number{

    let discount = 0;
    let isCustomerLifeYearsExceed5Years = new Date().getFullYear() -customer.joinedYear > _minYearsRequiredDiscount;
        if (customer.type === CustomerTypeEnum.Regular && totalOfItems > _minTotalRequiredDiscount ) {
          discount = totalOfItems * _discount2Percentage;
        } else if (customer.type === CustomerTypeEnum.Gold) {
          discount = totalOfItems * _discount5Percentage;
          if (isCustomerLifeYearsExceed5Years) discount = discount + totalOfItems * _discount2Percentage;
        } else if (customer.type === CustomerTypeEnum.Platinum) {
          discount = totalOfItems * _discount10Percentage;
          if (isCustomerLifeYearsExceed5Years) discount = discount + totalOfItems * _discount2Percentage;
        } else if (customer.type === CustomerTypeEnum.Employee) {
          discount = totalOfItems * _discount30Percentage;
        }
        return discount;
  }
 calcCoupons(couponCode:string,totalOfItems:number,customer : Customer):number{
     let couponDiscount =0;
  if (isThereACoupon(couponCode)) {
        if (isThisFirstOrder(couponCode,customer.orders.length)) {
          couponDiscount= totalOfItems * _discount10Percentage;
        } else if (isWeAreInNovMonth(couponCode)) {
         couponDiscount=  _discountBlackFriday;
        } else {
          this.log.push("Invalid coupon " + couponCode);
        }
      }
      return couponDiscount;
 }
 calcShipping(country:CountriesEnum,city:CitiesEnum,express:boolean){  

        if (country == CountriesEnum.EG) {
        return this.calcEgyptShipping(city,express);
        } else if (country == CountriesEnum.SA  || country == CountriesEnum.AE) {
        return express ?  250: 150;
        } else {
         return   express ?  400: 300;
        }
 }
 calcEgyptShipping(city:CitiesEnum,express:boolean){
  let shipping = 0 ;
  shipping = express ? 80: 40;       
  if (city == CitiesEnum.Cairo  || city ==CitiesEnum.Giza  ) shipping -= shipping - 10;
  return shipping;
 }
 canGetFreeShipping =(totalOfItems:number,customerType:CustomerTypeEnum)=>
  (totalOfItems > 1000 && customerType !== CustomerTypeEnum.Regular )
 
 calcWeight(items:Item[]):number{
   let weight = 0;
        for (const i of items) {
          if (i.category == categoriesEnum.Electronics) weight += 2 * i.qty;
          else if (i.category == categoriesEnum.Books) weight += 0.5 * i.qty;
          else weight += 1 * i.qty;
        }
        return weight
 }
 calcTax(country:CountriesEnum,totalOfItems:number):number{
      let tax = 0;
      if (country == CountriesEnum.EG) tax = totalOfItems * _taxEg;
      else if (country == CountriesEnum.SA) tax = totalOfItems * _taxSA;
      else if (country == CountriesEnum.AE) tax = totalOfItems * _taxAE;
      return tax;
 }
calcTotalOrder(totalOrderObj:TotalOrderProps){
totalOrderObj.shipping += this.isWeightIsOver(totalOrderObj.weight) ?
                                  totalOrderObj.weight * 5  :
                                  0;
let wrappedGiftCost = totalOrderObj.giftWrap ? _costForWrappedGift:0;
let totalDiscounts = totalOrderObj.discount + totalOrderObj.coupon;
let total = totalOrderObj.totalItems - totalDiscounts + totalOrderObj.shipping + totalOrderObj.tax + wrappedGiftCost;
return  Math.round(total * 100) / 100;
}
isWeightIsOver=(weight:number) => weight>_overWeight;

earnCustomerPoint = (customer:Customer,total:number)=>
customer.points += customer.type === CustomerTypeEnum.Employee ? 0: Math.floor(total / _pointPercentage);
ConfirmOrder(customer:Customer,total:number,items:Item[]){
  let email = new Email();
  customer.orders.push({ 
  items:items,
  total: total,
  date: new Date() });
  
 this.earnCustomerPoint(customer,total);

  let sendEmailProps:sendEmailProps = { 
      to:customer?.email??"",
      subject:_confirmationOrder,
      body:"Hi " + customer.name + ", your total is " + total + " EGP. Shipping to " +
          customer.street + ", " +customer.city + ", " + customer.zip + ", " + customer.country
    }
    email.sendEmail(sendEmailProps);
    this.log.push("Order processed for " + customer.email + " total=" + total);
}


 
}
type sendEmailProps ={
  to:string,
 subject: string,
  body: string
}
export class Email{
   sendEmail({to,subject,body}:sendEmailProps): void {
    console.log("EMAIL to=" + to + " subject=" + subject + " body=" + body);
  }

}
export class Print{

printInvoice(customer: Customer, items: Item[], total: number): string {
    let out = "INVOICE\n";
    out += customer.name + "\n";
    out += customer.street + ", " + customer.city + ", " + customer.zip + ", " + customer.country + "\n";
    out += "----------------\n";
    let sub = 0;
    for (const i of items) {
      out += i.name + " x" + i.qty + " = " + i.price * i.qty + "\n";
      sub = sub + i.price * i.qty;
    }
    out += "Subtotal: " + sub + "\n";
    let tax = 0;
    if (customer.country == "EG") tax = 14;
    else if (customer.country == "SA") tax = 15;
    else if (customer.country == "AE") tax = 5;
    out += "VAT: " + tax + "%\n";
    out += "TOTAL: " + total + " EGP\n";
    return out;
  }
}