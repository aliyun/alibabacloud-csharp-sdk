// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sddp20260120.Models
{
    public class CreateDataAssetShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of data assets to be authorized. The list must contain at least one item. Each item must provide <c>InstanceId</c> and specify the asset type by using <c>ProductCode</c> or <c>ProductId</c>.</para>
        /// </summary>
        [NameInMap("DataAssetList")]
        [Validation(Required=false)]
        public string DataAssetListShrink { get; set; }

        /// <summary>
        /// <para>The language code used in the request. Example for Simplified Chinese: <c>zh_cn</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh_cn</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
