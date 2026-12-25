// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class DescribeLoadBalancerListenersResponseBody : TeaModel {
        [NameInMap("Listeners")]
        [Validation(Required=false)]
        public DescribeLoadBalancerListenersResponseBodyListeners Listeners { get; set; }
        public class DescribeLoadBalancerListenersResponseBodyListeners : TeaModel {
            [NameInMap("Listener")]
            [Validation(Required=false)]
            public List<DescribeLoadBalancerListenersResponseBodyListenersListener> Listener { get; set; }
            public class DescribeLoadBalancerListenersResponseBodyListenersListener : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>[&quot;lbacl-5l6z7htcvy5hjrrfap2gt9vxb&quot;]</para>
                /// </summary>
                [NameInMap("AclIds")]
                [Validation(Required=false)]
                public DescribeLoadBalancerListenersResponseBodyListenersListenerAclIds AclIds { get; set; }
                public class DescribeLoadBalancerListenersResponseBodyListenersListenerAclIds : TeaModel {
                    [NameInMap("AclId")]
                    [Validation(Required=false)]
                    public List<string> AclId { get; set; }

                }

                /// <summary>
                /// <b>Example:</b>
                /// <para>success</para>
                /// </summary>
                [NameInMap("AclOpStatus")]
                [Validation(Required=false)]
                public string AclOpStatus { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("AclStatus")]
                [Validation(Required=false)]
                public string AclStatus { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>white</para>
                /// </summary>
                [NameInMap("AclType")]
                [Validation(Required=false)]
                public string AclType { get; set; }

                [NameInMap("BackendServerPort")]
                [Validation(Required=false)]
                public int? BackendServerPort { get; set; }

                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                [NameInMap("ForwardPort")]
                [Validation(Required=false)]
                public string ForwardPort { get; set; }

                [NameInMap("ListenerForward")]
                [Validation(Required=false)]
                public string ListenerForward { get; set; }

                [NameInMap("ListenerPort")]
                [Validation(Required=false)]
                public string ListenerPort { get; set; }

                [NameInMap("LoadBalancerId")]
                [Validation(Required=false)]
                public string LoadBalancerId { get; set; }

                [NameInMap("Protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

        }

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
        /// <para>The number of entries to return on each page during paging in a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F3B261DD-3858-4D3C-877D-303ADF374600</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>49</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
