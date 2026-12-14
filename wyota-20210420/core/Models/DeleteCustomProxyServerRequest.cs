// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class DeleteCustomProxyServerRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the office network where the custom proxy is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou+dir-363353****</para>
        /// </summary>
        [NameInMap("OfficeSiteId")]
        [Validation(Required=false)]
        public string OfficeSiteId { get; set; }

        /// <summary>
        /// <para>The region ID of the office network where the custom proxy is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("OfficeSiteRegion")]
        [Validation(Required=false)]
        public string OfficeSiteRegion { get; set; }

        /// <summary>
        /// <para>The ID of the proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pxy-0jl0****************</para>
        /// </summary>
        [NameInMap("ProxyId")]
        [Validation(Required=false)]
        public string ProxyId { get; set; }

    }

}
