// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeGatewayNFSClientsResponseBody : TeaModel {
        [NameInMap("ClientInfoList")]
        [Validation(Required=false)]
        public DescribeGatewayNFSClientsResponseBodyClientInfoList ClientInfoList { get; set; }
        public class DescribeGatewayNFSClientsResponseBodyClientInfoList : TeaModel {
            [NameInMap("ClientInfo")]
            [Validation(Required=false)]
            public List<DescribeGatewayNFSClientsResponseBodyClientInfoListClientInfo> ClientInfo { get; set; }
            public class DescribeGatewayNFSClientsResponseBodyClientInfoListClientInfo : TeaModel {
                [NameInMap("ClientIpAddr")]
                [Validation(Required=false)]
                public string ClientIpAddr { get; set; }

                [NameInMap("HasNFSv3")]
                [Validation(Required=false)]
                public bool? HasNFSv3 { get; set; }

                [NameInMap("HasNFSv40")]
                [Validation(Required=false)]
                public bool? HasNFSv40 { get; set; }

                [NameInMap("HasNFSv41")]
                [Validation(Required=false)]
                public bool? HasNFSv41 { get; set; }

            }

        }

        /// <summary>
        /// <para>The status code. The status code 200 indicates that the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number of the returned page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F694EBF3-59AB-1DDD-B5B4-87CB7D6A****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request was successful.</description></item>
        /// <item><description>false: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of clients.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>Indicates whether the gateway supports NFS v3 mounts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The gateway supports NFS v3 mounts.</description></item>
        /// <item><description>false: The gateway does not support NFS v3 mounts.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Version3Enabled")]
        [Validation(Required=false)]
        public bool? Version3Enabled { get; set; }

        /// <summary>
        /// <para>Indicates whether the gateway supports NFS v4.0 mounts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The gateway supports NFS v4.0 mounts.</description></item>
        /// <item><description>false: The gateway does not support NFS v4.0 mounts.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Version40Enabled")]
        [Validation(Required=false)]
        public bool? Version40Enabled { get; set; }

        /// <summary>
        /// <para>Indicates whether the gateway supports NFS v4.1 mounts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The gateway supports NFS v4.1 mounts.</description></item>
        /// <item><description>false: The gateway does not support NFS v4.1 mounts.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Version41Enabled")]
        [Validation(Required=false)]
        public bool? Version41Enabled { get; set; }

    }

}
