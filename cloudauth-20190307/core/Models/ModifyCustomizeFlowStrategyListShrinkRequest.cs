// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class ModifyCustomizeFlowStrategyListShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The product type. Currently, only <b>ANT_CLOUD_AUTH</b> (Financial-grade ID Verification) is supported. All other product types are retired.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANT_CLOUD_AUTH</para>
        /// </summary>
        [NameInMap("ProductType")]
        [Validation(Required=false)]
        public string ProductType { get; set; }

        /// <summary>
        /// <para>The list of policies.</para>
        /// </summary>
        [NameInMap("StrategyObject")]
        [Validation(Required=false)]
        public string StrategyObjectShrink { get; set; }

    }

}
