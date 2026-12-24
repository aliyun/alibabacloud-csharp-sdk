// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class ChangeResourceGroupInput : TeaModel {
        /// <summary>
        /// <para>The ID of the new resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-fxs0eyvcvb9s8ne</para>
        /// </summary>
        [NameInMap("NewResourceGroupId")]
        [Validation(Required=false)]
        public string NewResourceGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the resource to be transferred.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mpsttet-pkuwg0-gj-up-3634676511</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The name of the resource type. For functions in Function Compute 3.0, the resource type is ALIYUN::FC::FUNCTION, which can be abbreviated as function.</para>
        /// 
        /// <b>Example:</b>
        /// <para>function</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
