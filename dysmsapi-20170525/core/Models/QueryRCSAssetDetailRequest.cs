// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSAssetDetailRequest : TeaModel {
        /// <summary>
        /// <para>The asset code. This parameter is required and can be up to 64 characters in length. This code is returned when you create an asset by calling the CreateRCSAsset operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ASSET_1721932656000a1b2c3</para>
        /// </summary>
        [NameInMap("AssetCode")]
        [Validation(Required=false)]
        public string AssetCode { get; set; }

        /// <summary>
        /// <para>The signature name. This parameter is required and can be up to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Chinese name example</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

    }

}
