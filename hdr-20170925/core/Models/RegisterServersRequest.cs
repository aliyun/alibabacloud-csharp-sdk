// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class RegisterServersRequest : TeaModel {
        /// <summary>
        /// <para>Agent service port. Default is 9080.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9080</para>
        /// </summary>
        [NameInMap("AgentPort")]
        [Validation(Required=false)]
        public int? AgentPort { get; set; }

        /// <summary>
        /// <para>Server registration information</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;[{&quot;instanceId&quot;:&quot;i-uf60ngpe9sseu5gsgu45&quot;,&quot;privateIpAddress&quot;:&quot;192.168.1.198&quot;,&quot;osType&quot;:&quot;linux&quot;,&quot;osName&quot;:&quot;CentOS  7.8 64位&quot;,&quot;cpu&quot;:2,&quot;memory&quot;:4294967296,&quot;hostName&quot;:&quot;hdr-test&quot;}]&quot;</para>
        /// </summary>
        [NameInMap("ServerInstancesInfo")]
        [Validation(Required=false)]
        public string ServerInstancesInfo { get; set; }

        /// <summary>
        /// <para>Site pair ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-000cm9ax8sgzwujrzdwt</para>
        /// </summary>
        [NameInMap("SitePairId")]
        [Validation(Required=false)]
        public string SitePairId { get; set; }

    }

}
