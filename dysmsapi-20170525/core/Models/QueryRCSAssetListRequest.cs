// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSAssetListRequest : TeaModel {
        /// <summary>
        /// <para>The asset code. This parameter is required and can be up to 64 characters in length. This code is returned when you create an asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ASSET_1721932656000a1b2c3</para>
        /// </summary>
        [NameInMap("AssetCode")]
        [Validation(Required=false)]
        public string AssetCode { get; set; }

        /// <summary>
        /// <para>The expiration status filter. If this parameter is not specified, all assets are returned. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: not expired.</description></item>
        /// <item><description><b>1</b>: expired.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ExpireStatus")]
        [Validation(Required=false)]
        public long? ExpireStatus { get; set; }

        /// <summary>
        /// <para>The current page number, starting from 1. The value must be greater than 0.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public long? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 50.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The signature name. This parameter is required and can be up to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Chinese_Signature</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

    }

}
