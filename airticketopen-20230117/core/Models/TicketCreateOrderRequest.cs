// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketCreateOrderRequest : TeaModel {
        /// <summary>
        /// <para>The distributor account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("AccountNo")]
        [Validation(Required=false)]
        public long? AccountNo { get; set; }

        /// <summary>
        /// <para>The contact person.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Contact")]
        [Validation(Required=false)]
        public TicketCreateOrderRequestContact Contact { get; set; }
        public class TicketCreateOrderRequestContact : TeaModel {
            /// <summary>
            /// <para>The certificate number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11010519900301001X</para>
            /// </summary>
            [NameInMap("CertificateNo")]
            [Validation(Required=false)]
            public string CertificateNo { get; set; }

            /// <summary>
            /// <para>The certificate type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: ID card.</description></item>
            /// <item><description>2: Passport.</description></item>
            /// <item><description>3: Student ID card.</description></item>
            /// <item><description>4: Military ID card.</description></item>
            /// <item><description>5: Home Return Permit.</description></item>
            /// <item><description>6: Mainland Travel Permit for Taiwan Residents.</description></item>
            /// <item><description>7: Exit-Entry Permit for Travelling to and from Hong Kong and Macao.</description></item>
            /// <item><description>8: International Seafarer Certificate.</description></item>
            /// <item><description>9: Permanent Residence Identity Card for Aliens.</description></item>
            /// <item><description>10: Police Officer Certificate.</description></item>
            /// <item><description>11: Soldier Certificate.</description></item>
            /// <item><description>12: Exit-Entry Permit for Travelling to and from Taiwan.</description></item>
            /// <item><description>13: Entry Permit for Taiwan.</description></item>
            /// <item><description>14: Household register.</description></item>
            /// <item><description>15: Birth certificate.</description></item>
            /// <item><description>16: Driver&quot;s license.</description></item>
            /// <item><description>17: Residence Permit for Hong Kong and Macao Residents.</description></item>
            /// <item><description>18: Residence Permit for Taiwan Residents.</description></item>
            /// <item><description>1000: Other.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CertificateType")]
            [Validation(Required=false)]
            public int? CertificateType { get; set; }

            /// <summary>
            /// <para>The country calling code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86</para>
            /// </summary>
            [NameInMap("DialingCode")]
            [Validation(Required=false)]
            public string DialingCode { get; set; }

            /// <summary>
            /// <para>The email address.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:test@example.com">test@example.com</a></para>
            /// </summary>
            [NameInMap("Email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <para>The last name in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ZHANG</para>
            /// </summary>
            [NameInMap("FirstName")]
            [Validation(Required=false)]
            public string FirstName { get; set; }

            /// <summary>
            /// <para>The first name in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SAN</para>
            /// </summary>
            [NameInMap("LastName")]
            [Validation(Required=false)]
            public string LastName { get; set; }

            /// <summary>
            /// <para>The mobile phone number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>13800000000</para>
            /// </summary>
            [NameInMap("Mobile")]
            [Validation(Required=false)]
            public string Mobile { get; set; }

            /// <summary>
            /// <para>The full name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>John Doe</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The distributor order ID. This value must be unique.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("DistributorOrderId")]
        [Validation(Required=false)]
        public string DistributorOrderId { get; set; }

        /// <summary>
        /// <para>The ticket product.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("OrderProduct")]
        [Validation(Required=false)]
        public TicketCreateOrderRequestOrderProduct OrderProduct { get; set; }
        public class TicketCreateOrderRequestOrderProduct : TeaModel {
            /// <summary>
            /// <para>The distribution unit price.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("DistributionPrice")]
            [Validation(Required=false)]
            public TicketCreateOrderRequestOrderProductDistributionPrice DistributionPrice { get; set; }
            public class TicketCreateOrderRequestOrderProductDistributionPrice : TeaModel {
                /// <summary>
                /// <para>The amount in the smallest unit of the currency.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10000</para>
                /// </summary>
                [NameInMap("Amount")]
                [Validation(Required=false)]
                public long? Amount { get; set; }

                /// <summary>
                /// <para>The currency code, such as USD or CNY.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>USD</para>
                /// </summary>
                [NameInMap("CurrencyCode")]
                [Validation(Required=false)]
                public string CurrencyCode { get; set; }

            }

            /// <summary>
            /// <para>The product ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public string ProductId { get; set; }

            /// <summary>
            /// <para>The travel date. Format: yyyy-MM-dd.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-01</para>
            /// </summary>
            [NameInMap("TravelDate")]
            [Validation(Required=false)]
            public string TravelDate { get; set; }

        }

        /// <summary>
        /// <para>The purchase quantity.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Quantity")]
        [Validation(Required=false)]
        public int? Quantity { get; set; }

        /// <summary>
        /// <para>The total distribution price of the order.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TotalDistributionPrice")]
        [Validation(Required=false)]
        public TicketCreateOrderRequestTotalDistributionPrice TotalDistributionPrice { get; set; }
        public class TicketCreateOrderRequestTotalDistributionPrice : TeaModel {
            /// <summary>
            /// <para>The amount in the smallest unit of the currency.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("Amount")]
            [Validation(Required=false)]
            public long? Amount { get; set; }

            /// <summary>
            /// <para>The currency code, such as USD or CNY.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>USD</para>
            /// </summary>
            [NameInMap("CurrencyCode")]
            [Validation(Required=false)]
            public string CurrencyCode { get; set; }

        }

        /// <summary>
        /// <para>The list of travelers.</para>
        /// </summary>
        [NameInMap("Travelers")]
        [Validation(Required=false)]
        public List<TicketCreateOrderRequestTravelers> Travelers { get; set; }
        public class TicketCreateOrderRequestTravelers : TeaModel {
            /// <summary>
            /// <para>The birthday. Format: yyyy-MM-dd.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1990-01-01</para>
            /// </summary>
            [NameInMap("Birthday")]
            [Validation(Required=false)]
            public string Birthday { get; set; }

            /// <summary>
            /// <para>The certificate number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890</para>
            /// </summary>
            [NameInMap("CertificateNo")]
            [Validation(Required=false)]
            public string CertificateNo { get; set; }

            /// <summary>
            /// <para>The certificate type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: ID card.</description></item>
            /// <item><description>2: Passport.</description></item>
            /// <item><description>3: Student ID card.</description></item>
            /// <item><description>4: Military ID card.</description></item>
            /// <item><description>5: Home Return Permit.</description></item>
            /// <item><description>6: Mainland Travel Permit for Taiwan Residents.</description></item>
            /// <item><description>7: Exit-Entry Permit for Travelling to and from Hong Kong and Macao.</description></item>
            /// <item><description>8: International Seafarer Certificate.</description></item>
            /// <item><description>9: Permanent Residence Identity Card for Aliens.</description></item>
            /// <item><description>10: Police Officer Certificate.</description></item>
            /// <item><description>11: Soldier Certificate.</description></item>
            /// <item><description>12: Exit-Entry Permit for Travelling to and from Taiwan.</description></item>
            /// <item><description>13: Entry Permit for Taiwan.</description></item>
            /// <item><description>14: Household register.</description></item>
            /// <item><description>15: Birth certificate.</description></item>
            /// <item><description>16: Driver&quot;s license.</description></item>
            /// <item><description>17: Residence Permit for Hong Kong and Macao Residents.</description></item>
            /// <item><description>18: Residence Permit for Taiwan Residents.</description></item>
            /// <item><description>1000: Other.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CertificateType")]
            [Validation(Required=false)]
            public int? CertificateType { get; set; }

            /// <summary>
            /// <para>The country calling code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86</para>
            /// </summary>
            [NameInMap("DialingCode")]
            [Validation(Required=false)]
            public string DialingCode { get; set; }

            /// <summary>
            /// <para>The email address.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:example@example.com">example@example.com</a></para>
            /// </summary>
            [NameInMap("Email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <para>The last name in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang</para>
            /// </summary>
            [NameInMap("FirstName")]
            [Validation(Required=false)]
            public string FirstName { get; set; }

            /// <summary>
            /// <para>The gender. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: Male.</description></item>
            /// <item><description>2: Female.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Gender")]
            [Validation(Required=false)]
            public int? Gender { get; set; }

            /// <summary>
            /// <para>The first name in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>San</para>
            /// </summary>
            [NameInMap("LastName")]
            [Validation(Required=false)]
            public string LastName { get; set; }

            /// <summary>
            /// <para>The mobile phone number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>13800000000</para>
            /// </summary>
            [NameInMap("Mobile")]
            [Validation(Required=false)]
            public string Mobile { get; set; }

            /// <summary>
            /// <para>The full name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>John Doe</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The nationality.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CN</para>
            /// </summary>
            [NameInMap("Nationality")]
            [Validation(Required=false)]
            public string Nationality { get; set; }

        }

    }

}
