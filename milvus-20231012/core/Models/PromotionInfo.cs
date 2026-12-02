// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Milvus20231012.Models
{
    public class PromotionInfo : TeaModel {
        /// <summary>
        /// <para>The available discount amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20.0000</para>
        /// </summary>
        [NameInMap("canPromFee")]
        [Validation(Required=false)]
        public string CanPromFee { get; set; }

        /// <summary>
        /// <para>Specifies whether the promotion is selected.</para>
        /// </summary>
        [NameInMap("isSelected")]
        [Validation(Required=false)]
        public bool? IsSelected { get; set; }

        /// <summary>
        /// <para>The promotion description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample coupon deduction of 20 CNY</para>
        /// </summary>
        [NameInMap("promotionDesc")]
        [Validation(Required=false)]
        public string PromotionDesc { get; set; }

        /// <summary>
        /// <para>The promotion name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample coupon</para>
        /// </summary>
        [NameInMap("promotionName")]
        [Validation(Required=false)]
        public string PromotionName { get; set; }

        /// <summary>
        /// <para>The promotion option code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>youhui_quan</para>
        /// </summary>
        [NameInMap("promotionOptionCode")]
        [Validation(Required=false)]
        public string PromotionOptionCode { get; set; }

        /// <summary>
        /// <para>The promotion option number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>83600000001</para>
        /// </summary>
        [NameInMap("promotionOptionNo")]
        [Validation(Required=false)]
        public string PromotionOptionNo { get; set; }

        /// <summary>
        /// <para>Indicates whether the promotion is selected.</para>
        /// </summary>
        [NameInMap("selected")]
        [Validation(Required=false)]
        public bool? Selected { get; set; }

    }

}
