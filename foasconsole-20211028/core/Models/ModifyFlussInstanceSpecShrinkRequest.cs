// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Foasconsole20211028.Models
{
    public class ModifyFlussInstanceSpecShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The target resource specifications after the specification change, specified in the FlussResourceSpec structure. For example, you can specify the node specifications of TabletServer in the target specifications.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("FlussResourceSpec")]
        [Validation(Required=false)]
        public string FlussResourceSpecShrink { get; set; }

        /// <summary>
        /// <para>The ID of the Fluss instance whose resource specifications you want to modify.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fluss-cn-gyj4k2tbg01</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The coupon code used for this specification change.</para>
        /// 
        /// <b>Example:</b>
        /// <para>500011220010099</para>
        /// </summary>
        [NameInMap("PromotionCode")]
        [Validation(Required=false)]
        public string PromotionCode { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>Specifies whether to use a coupon for this specification change.</para>
        /// </summary>
        [NameInMap("UsePromotionCode")]
        [Validation(Required=false)]
        public bool? UsePromotionCode { get; set; }

    }

}
