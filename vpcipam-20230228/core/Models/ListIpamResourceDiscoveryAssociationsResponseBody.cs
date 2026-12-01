// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamResourceDiscoveryAssociationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned on the current page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>A list of association details.</para>
        /// </summary>
        [NameInMap("IpamResourceDiscoveryAssociations")]
        [Validation(Required=false)]
        public List<ListIpamResourceDiscoveryAssociationsResponseBodyIpamResourceDiscoveryAssociations> IpamResourceDiscoveryAssociations { get; set; }
        public class ListIpamResourceDiscoveryAssociationsResponseBodyIpamResourceDiscoveryAssociations : TeaModel {
            /// <summary>
            /// <para>The ID of the IPAM instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-ccxbnsbhew0d6t****</para>
            /// </summary>
            [NameInMap("IpamId")]
            [Validation(Required=false)]
            public string IpamId { get; set; }

            /// <summary>
            /// <para>The ID of the resource discovery instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-res-disco-jt5f2af2u6nk2z321****</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryId")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryId { get; set; }

            /// <summary>
            /// <para>The ID of the Alibaba Cloud account that owns the resource discovery instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1210123456******</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryOwnerId")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryOwnerId { get; set; }

            /// <summary>
            /// <para>The status of the resource discovery instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Creating</b></para>
            /// </description></item>
            /// <item><description><para><b>Created</b></para>
            /// </description></item>
            /// <item><description><para><b>Modifying</b></para>
            /// </description></item>
            /// <item><description><para><b>Deleting</b></para>
            /// </description></item>
            /// <item><description><para><b>Deleted</b></para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryStatus")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryStatus { get; set; }

            /// <summary>
            /// <para>The type of the resource discovery. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>system</b>: a default resource discovery that is automatically created by the system.</para>
            /// </description></item>
            /// <item><description><para><b>custom</b>: a custom resource discovery that is created by a user.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>custom</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryType")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryType { get; set; }

            /// <summary>
            /// <para>The association status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Created</b></para>
            /// </description></item>
            /// <item><description><para><b>Deleted</b></para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries returned per page. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token to use to retrieve the next page of results. This value is empty when there are no more results to return.</para>
        /// <list type="bullet">
        /// <item><description><para>If <b>NextToken</b> is empty, no subsequent query is needed.</para>
        /// </description></item>
        /// <item><description><para>If <b>NextToken</b> is not empty, its value is the token to start the next query.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F28A239E-F88D-500E-ADE7-FA5E8CA3A170</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that match the query criteria.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
