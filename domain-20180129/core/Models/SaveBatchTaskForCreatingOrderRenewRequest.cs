// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class SaveBatchTaskForCreatingOrderRenewRequest : TeaModel {
        /// <summary>
        /// <para>The voucher ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12312412</para>
        /// </summary>
        [NameInMap("CouponNo")]
        [Validation(Required=false)]
        public string CouponNo { get; set; }

        /// <summary>
        /// <para>The language of the error message returned by the API operation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// <para>Default value: <b>en</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The list of parameters for domain name renewal.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("OrderRenewParam")]
        [Validation(Required=false)]
        public List<SaveBatchTaskForCreatingOrderRenewRequestOrderRenewParam> OrderRenewParam { get; set; }
        public class SaveBatchTaskForCreatingOrderRenewRequestOrderRenewParam : TeaModel {
            /// <summary>
            /// <para>The current expiration date of the domain name. The value is the number of milliseconds between 00:00:00 on January 1, 1970 (UTC) and the current expiration date of the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1522080000000</para>
            /// </summary>
            [NameInMap("CurrentExpirationDate")]
            [Validation(Required=false)]
            public long? CurrentExpirationDate { get; set; }

            /// <summary>
            /// <para>The domain name. If multiple domain names are involved, specify a list of domain names. You can call the <a href="https://help.aliyun.com/document_detail/67712.html">QueryDomainList</a> operation to obtain the domain name list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Aliyun.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

            /// <summary>
            /// <para>Specifies whether to allow the renewal of premium domain names.</para>
            /// </summary>
            [NameInMap("PermitPremiumRenew")]
            [Validation(Required=false)]
            public bool? PermitPremiumRenew { get; set; }

            /// <summary>
            /// <para>The renewal period in years. Default value: <b>1</b>. Valid values: <b>1</b> to <b>10</b>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SubscriptionDuration")]
            [Validation(Required=false)]
            public int? SubscriptionDuration { get; set; }

        }

        /// <summary>
        /// <para>The coupon ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123123123</para>
        /// </summary>
        [NameInMap("PromotionNo")]
        [Validation(Required=false)]
        public string PromotionNo { get; set; }

        /// <summary>
        /// <para>Specifies whether to use a voucher. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: No.</description></item>
        /// <item><description><b>true</b>: Yes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UseCoupon")]
        [Validation(Required=false)]
        public bool? UseCoupon { get; set; }

        /// <summary>
        /// <para>Specifies whether to use a coupon. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: No.</description></item>
        /// <item><description><b>true</b>: Yes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UsePromotion")]
        [Validation(Required=false)]
        public bool? UsePromotion { get; set; }

        /// <summary>
        /// <para>The IP address of the user. You can set this parameter to <b>127.0.0.1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1</para>
        /// </summary>
        [NameInMap("UserClientIp")]
        [Validation(Required=false)]
        public string UserClientIp { get; set; }

    }

}
