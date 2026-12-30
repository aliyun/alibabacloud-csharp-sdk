// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class InstallHybridProxyRequest : TeaModel {
        /// <summary>
        /// <para>The name of the cluster.</para>
        /// <para>This parameter is required. If it is not provided, the service returns HTTP 400 with the error message Illegal parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>proxy-test</para>
        /// </summary>
        [NameInMap("ClusterName")]
        [Validation(Required=false)]
        public string ClusterName { get; set; }

        /// <summary>
        /// <para>The client installation code.</para>
        /// <para>This parameter is required. If it is not provided, the service returns HTTP 400 with the error message Illegal parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Z9c8SA</para>
        /// </summary>
        [NameInMap("InstallCode")]
        [Validation(Required=false)]
        public string InstallCode { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The list of UUIDs for the proxy machines.</para>
        /// <para>This parameter is required. If it is not provided, the service returns HTTP 400 with the error message Illegal parameter.</para>
        /// </summary>
        [NameInMap("YundunUuids")]
        [Validation(Required=false)]
        public List<string> YundunUuids { get; set; }

    }

}
