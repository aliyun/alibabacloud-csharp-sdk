// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class Promotion : TeaModel {
        /// <summary>
        /// <para>The product code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The coupon description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5 CNY coupon (valid until August 11, 2023)</para>
        /// </summary>
        [NameInMap("PromotionDesc")]
        [Validation(Required=false)]
        public string PromotionDesc { get; set; }

        /// <summary>
        /// <para>The coupon name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5 CNY coupon</para>
        /// </summary>
        [NameInMap("PromotionName")]
        [Validation(Required=false)]
        public string PromotionName { get; set; }

        /// <summary>
        /// <para>The coupon code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>youhui_quan</para>
        /// </summary>
        [NameInMap("PromotionOptionCode")]
        [Validation(Required=false)]
        public string PromotionOptionCode { get; set; }

        /// <summary>
        /// <para>The coupon number.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ABC123</para>
        /// </summary>
        [NameInMap("PromotionOptionNo")]
        [Validation(Required=false)]
        public string PromotionOptionNo { get; set; }

    }

}
