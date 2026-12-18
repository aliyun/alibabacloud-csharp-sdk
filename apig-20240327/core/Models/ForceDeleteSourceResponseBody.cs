// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ForceDeleteSourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. Ok is returned when the request is successful. When the preview is successful, you must also check data.blocker.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The impact preview for a force delete. This field is empty when the confirmation is successful.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ForceDeleteSourceResponseBodyData Data { get; set; }
        public class ForceDeleteSourceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The business reason that prevents a force delete. The confirmation token is not returned when a blocker exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>LastMountedACKSource</para>
            /// </summary>
            [NameInMap("blocker")]
            [Validation(Required=false)]
            public string Blocker { get; set; }

            /// <summary>
            /// <para>The short-lived confirmation token for the user, source, and impact list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zm9yY2UgZGVsZXRlIGRvY3VtZW50YXRpb24gdG9rZW4</para>
            /// </summary>
            [NameInMap("confirmationToken")]
            [Validation(Required=false)]
            public string ConfirmationToken { get; set; }

            /// <summary>
            /// <para>Other mounted ACK sources on the same gateway. A maximum of one item is returned for each cluster. You must verify whether these clusters can provide services with the same name, namespace, and port, and whether the backend instances are available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;sourceId&quot;:&quot;src-dc000000000000000002&quot;,&quot;name&quot;:&quot;ack-source-b&quot;,&quot;clusterId&quot;:&quot;c00000000000000000000000000000002&quot;}]</para>
            /// </summary>
            [NameInMap("remainingSources")]
            [Validation(Required=false)]
            public List<ForceDeleteSourceResponseBodyDataRemainingSources> RemainingSources { get; set; }
            public class ForceDeleteSourceResponseBodyDataRemainingSources : TeaModel {
                /// <summary>
                /// <para>The ID of the ACK cluster to which the target service source belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c00000000000000000000000000000001</para>
                /// </summary>
                [NameInMap("clusterId")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

                /// <summary>
                /// <para>The name of the target ACK service source in the gateway.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ack-source-a</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the target ACK service source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>src-dc000000000000000001</para>
                /// </summary>
                [NameInMap("sourceId")]
                [Validation(Required=false)]
                public string SourceId { get; set; }

            }

            /// <summary>
            /// <para>The routes or HTTP API publishing environments that reference the affected services, including saved or published backend references. The serviceIds field lists the IDs of the associated affected services.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;routeId&quot;:&quot;gr-dc000000000000000001&quot;,&quot;name&quot;:&quot;httpbin&quot;,&quot;kind&quot;:&quot;GatewayRoute&quot;,&quot;serviceIds&quot;:[&quot;svc-dc000000000000000001&quot;]}]</para>
            /// </summary>
            [NameInMap("routes")]
            [Validation(Required=false)]
            public List<ForceDeleteSourceResponseBodyDataRoutes> Routes { get; set; }
            public class ForceDeleteSourceResponseBodyDataRoutes : TeaModel {
                /// <summary>
                /// <para>The deployment status. Valid values: NotDeployed, Deploying, Deployed, and DeployFailed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Deployed</para>
                /// </summary>
                [NameInMap("deployStatus")]
                [Validation(Required=false)]
                public string DeployStatus { get; set; }

                /// <summary>
                /// <para>The ID of the environment where the route resides. This field is not returned when kind is GatewayRoute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>env-xxx</para>
                /// </summary>
                [NameInMap("environmentId")]
                [Validation(Required=false)]
                public string EnvironmentId { get; set; }

                /// <summary>
                /// <para>The ID of the HTTP API to which the route belongs. This field is not returned when kind is GatewayRoute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>api-xxx</para>
                /// </summary>
                [NameInMap("httpApiId")]
                [Validation(Required=false)]
                public string HttpApiId { get; set; }

                /// <summary>
                /// <para>The route type. Valid values: GatewayRoute, HttpApiRoute, HttpApiOperation, and HttpApiEnvironment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GatewayRoute</para>
                /// </summary>
                [NameInMap("kind")]
                [Validation(Required=false)]
                public string Kind { get; set; }

                /// <summary>
                /// <para>The name of the affected route.</para>
                /// 
                /// <b>Example:</b>
                /// <para>httpbin</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the affected route or HTTP API published route. The specific type is indicated by the kind field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gr-dc000000000000000001</para>
                /// </summary>
                [NameInMap("routeId")]
                [Validation(Required=false)]
                public string RouteId { get; set; }

                /// <summary>
                /// <para>The list of IDs of the affected services referenced by the route.</para>
                /// </summary>
                [NameInMap("serviceIds")]
                [Validation(Required=false)]
                public List<string> ServiceIds { get; set; }

            }

            /// <summary>
            /// <para>The gateway services to be verified, including services that have recorded references to the target source and Kubernetes services that may be affected in the same gateway. The referencesSource field indicates whether a reference to the target source is recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;serviceId&quot;:&quot;svc-dc000000000000000001&quot;,&quot;name&quot;:&quot;httpbin&quot;,&quot;namespace&quot;:&quot;default&quot;,&quot;ports&quot;:[{&quot;name&quot;:&quot;http&quot;,&quot;port&quot;:80,&quot;protocol&quot;:&quot;HTTP&quot;}],&quot;referencesSource&quot;:true}]</para>
            /// </summary>
            [NameInMap("services")]
            [Validation(Required=false)]
            public List<ForceDeleteSourceResponseBodyDataServices> Services { get; set; }
            public class ForceDeleteSourceResponseBodyDataServices : TeaModel {
                /// <summary>
                /// <para>The name of the Kubernetes service.</para>
                /// 
                /// <b>Example:</b>
                /// <para>httpbin</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The namespace of the Kubernetes service.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("namespace")]
                [Validation(Required=false)]
                public string Namespace { get; set; }

                /// <summary>
                /// <para>The list of ports listened to by the service.</para>
                /// </summary>
                [NameInMap("ports")]
                [Validation(Required=false)]
                public List<ForceDeleteSourceResponseBodyDataServicesPorts> Ports { get; set; }
                public class ForceDeleteSourceResponseBodyDataServicesPorts : TeaModel {
                    /// <summary>
                    /// <para>The name of the service port, such as http.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>http</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The port number listened to by the service.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>80</para>
                    /// </summary>
                    [NameInMap("port")]
                    [Validation(Required=false)]
                    public int? Port { get; set; }

                    /// <summary>
                    /// <para>The service protocol. Valid values: HTTP, HTTPS, TCP, UDP, GRPC, and DUBBO.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>HTTP</para>
                    /// </summary>
                    [NameInMap("protocol")]
                    [Validation(Required=false)]
                    public string Protocol { get; set; }

                }

                /// <summary>
                /// <para>Indicates whether a reference to the target source is recorded. A value of false indicates that the service may be affected.</para>
                /// </summary>
                [NameInMap("referencesSource")]
                [Validation(Required=false)]
                public bool? ReferencesSource { get; set; }

                /// <summary>
                /// <para>The ID of the gateway service, which corresponds to the affected service to be verified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>svc-dc000000000000000001</para>
                /// </summary>
                [NameInMap("serviceId")]
                [Validation(Required=false)]
                public string ServiceId { get; set; }

            }

            /// <summary>
            /// <para>The target ACK source.</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public ForceDeleteSourceResponseBodyDataSource Source { get; set; }
            public class ForceDeleteSourceResponseBodyDataSource : TeaModel {
                /// <summary>
                /// <para>The ID of the ACK cluster to which the target service source belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c00000000000000000000000000000001</para>
                /// </summary>
                [NameInMap("clusterId")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

                /// <summary>
                /// <para>The name of the target ACK service source in the gateway.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ack-source-a</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the target ACK service source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>src-dc000000000000000001</para>
                /// </summary>
                [NameInMap("sourceId")]
                [Validation(Required=false)]
                public string SourceId { get; set; }

            }

            /// <summary>
            /// <para>The traffic interruption risks and the items to be verified by the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The gateway services and routes will be retained. Verify the remaining ACK clusters provide Services with the same names, namespaces, and ports and have available backends. Affected routes may lose traffic or return 503.</para>
            /// </summary>
            [NameInMap("warning")]
            [Validation(Required=false)]
            public string Warning { get; set; }

        }

        /// <summary>
        /// <para>The error message returned when the request fails. This field can be omitted when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>preview the current impact and confirm it before force deleting the ACK source.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A28C95D0-073A-4E5E-A601-82283F4DB922</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
