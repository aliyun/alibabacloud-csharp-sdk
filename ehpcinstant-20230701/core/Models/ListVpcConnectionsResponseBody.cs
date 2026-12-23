// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class ListVpcConnectionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>896D338C-E4F4-41EC-A154-D605E5DE****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the request conditions. This parameter is optional and is not returned by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>40</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>The array of network connections.</para>
        /// </summary>
        [NameInMap("VpcConnections")]
        [Validation(Required=false)]
        public List<ListVpcConnectionsResponseBodyVpcConnections> VpcConnections { get; set; }
        public class ListVpcConnectionsResponseBodyVpcConnections : TeaModel {
            /// <summary>
            /// <para>The creation time of the network connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-25 16:25:31</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the network connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>connection1</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The VPC information on the managed side.</para>
            /// </summary>
            [NameInMap("ManagedVpc")]
            [Validation(Required=false)]
            public ListVpcConnectionsResponseBodyVpcConnectionsManagedVpc ManagedVpc { get; set; }
            public class ListVpcConnectionsResponseBodyVpcConnectionsManagedVpc : TeaModel {
                /// <summary>
                /// <para>The CIDR block of the managed VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.0.0.0/8</para>
                /// </summary>
                [NameInMap("VpcCidr")]
                [Validation(Required=false)]
                public string VpcCidr { get; set; }

                /// <summary>
                /// <para>The ID of the managed VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-xxx</para>
                /// </summary>
                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

            }

            /// <summary>
            /// <para>The name of the network connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpcconnection</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the network connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Available</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The update time of the network connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-25 16:25:31</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The VPC information on the user side.</para>
            /// </summary>
            [NameInMap("UserVpc")]
            [Validation(Required=false)]
            public ListVpcConnectionsResponseBodyVpcConnectionsUserVpc UserVpc { get; set; }
            public class ListVpcConnectionsResponseBodyVpcConnectionsUserVpc : TeaModel {
                /// <summary>
                /// <para>The CIDR block of the user VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.0.0.0/8</para>
                /// </summary>
                [NameInMap("VpcCidr")]
                [Validation(Required=false)]
                public string VpcCidr { get; set; }

                /// <summary>
                /// <para>The ID of the user VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-xxx</para>
                /// </summary>
                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

            }

            /// <summary>
            /// <para>The ID of the network connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vc-xxx</para>
            /// </summary>
            [NameInMap("VpcConnectionId")]
            [Validation(Required=false)]
            public string VpcConnectionId { get; set; }

        }

    }

}
