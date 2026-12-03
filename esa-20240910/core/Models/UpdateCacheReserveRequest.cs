// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class UpdateCacheReserveRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the cache reserve instance. The value is the instance identity returned after you purchase the cache reserve feature.</para>
        /// <remarks>
        /// <para>You must specify this parameter when Enable is set to on. If this parameter is not specified, the operation returns the InvalidParameter.Configs fault, which indicates a configuration parameter fault.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cr_hk_123456789</para>
        /// </summary>
        [NameInMap("CacheReserveInstanceId")]
        [Validation(Required=false)]
        public string CacheReserveInstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>on</b>: Enables the feature.</description></item>
        /// <item><description><b>off</b>: shutdown.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You must explicitly specify the Enable parameter when you invoke this operation. If this parameter is not specified, the operation returns the InvalidParameter.Configs fault, which indicates a configuration parameter fault. shutdown (off) also requires the site plan to support the cache reserve feature. If the plan does not support this feature, the operation returns the FunctionQuotaCheckFailed fault, which indicates that the current plan does not support the restricted function.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>on</para>
        /// </summary>
        [NameInMap("Enable")]
        [Validation(Required=false)]
        public string Enable { get; set; }

        /// <summary>
        /// <para>The ID of the site. You can call the <a href="https://help.aliyun.com/document_detail/2850189.html">ListSites</a> operation to obtain the site ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456****</para>
        /// </summary>
        [NameInMap("SiteId")]
        [Validation(Required=false)]
        public long? SiteId { get; set; }

    }

}
