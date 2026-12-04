// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eas20210701.Models
{
    public class DescribeGroupEndpointsResponseBody : TeaModel {
        /// <summary>
        /// <para>The service token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Nzc5N2FhNTM4OTQ0YzBmYTIy<b><b>ZTUxN2NkYjg4MTJmMWQxZmY1</b></b></para>
        /// </summary>
        [NameInMap("AccessToken")]
        [Validation(Required=false)]
        public string AccessToken { get; set; }

        /// <summary>
        /// <para>The list of group endpoints.</para>
        /// </summary>
        [NameInMap("Endpoints")]
        [Validation(Required=false)]
        public List<DescribeGroupEndpointsResponseBodyEndpoints> Endpoints { get; set; }
        public class DescribeGroupEndpointsResponseBodyEndpoints : TeaModel {
            /// <summary>
            /// <para>The backend access ID, which depends on the EndpointType:</para>
            /// <list type="bullet">
            /// <item><description>DefaultGateway: default</description></item>
            /// <item><description>PrivateGateway: the dedicated gateway ID</description></item>
            /// <item><description>Nlb: the NLB instance ID</description></item>
            /// <item><description>Nacos: the Nacos instance ID</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>gw-26340kjxjx8l3r****</para>
            /// </summary>
            [NameInMap("BackendId")]
            [Validation(Required=false)]
            public string BackendId { get; set; }

            /// <summary>
            /// <para>The access method for the service endpoint. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DefaultGateway: shared gateway</description></item>
            /// <item><description>PrivateGateway: dedicated gateway</description></item>
            /// <item><description>Nlb: attached NLB</description></item>
            /// <item><description>Nacos: attached Nacos</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PrivateGateway</para>
            /// </summary>
            [NameInMap("EndpointType")]
            [Validation(Required=false)]
            public string EndpointType { get; set; }

            /// <summary>
            /// <para>The complete access address.</para>
            /// </summary>
            [NameInMap("InternetEndpoints")]
            [Validation(Required=false)]
            public List<string> InternetEndpoints { get; set; }

            /// <summary>
            /// <para>The complete access address.</para>
            /// </summary>
            [NameInMap("IntranetEndpoints")]
            [Validation(Required=false)]
            public List<string> IntranetEndpoints { get; set; }

            /// <summary>
            /// <para>The address type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Group: service group address</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Group</para>
            /// </summary>
            [NameInMap("PathType")]
            [Validation(Required=false)]
            public string PathType { get; set; }

            /// <summary>
            /// <para>The port. This parameter has a value only when NLB or Nacos is attached.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8080</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public int? Port { get; set; }

        }

        /// <summary>
        /// <para>The response description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Execution succeeded</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>890772EF-3AD6-129A-8E15-8F349C944783</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
