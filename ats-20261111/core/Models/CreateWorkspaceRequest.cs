// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class CreateWorkspaceRequest : TeaModel {
        /// <summary>
        /// <para>客户端生成的幂等标识。同一次操作重试时复用原值。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>login-regression-001</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>客户V交换机 ID 列表。</para>
        /// </summary>
        [NameInMap("CustomerVSwitchIds")]
        [Validation(Required=false)]
        public List<string> CustomerVSwitchIds { get; set; }

        /// <summary>
        /// <para>客户VPC ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1example00000000001</para>
        /// </summary>
        [NameInMap("CustomerVpcId")]
        [Validation(Required=false)]
        public string CustomerVpcId { get; set; }

        /// <summary>
        /// <para>客户VPC地域。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("CustomerVpcRegion")]
        [Validation(Required=false)]
        public string CustomerVpcRegion { get; set; }

        /// <summary>
        /// <para>对该条目内容或用途的说明。</para>
        /// 
        /// <b>Example:</b>
        /// <para>验证测试环境中的登录功能</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>名称。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>登录回归</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>探测目标列表。</para>
        /// </summary>
        [NameInMap("ProbeTargets")]
        [Validation(Required=false)]
        public List<CreateWorkspaceRequestProbeTargets> ProbeTargets { get; set; }
        public class CreateWorkspaceRequestProbeTargets : TeaModel {
            /// <summary>
            /// <para>地址。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>app.example.com</para>
            /// </summary>
            [NameInMap("Address")]
            [Validation(Required=false)]
            public string Address { get; set; }

            /// <summary>
            /// <para>TCP 探测的目标端口。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>443</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public long? Port { get; set; }

        }

        /// <summary>
        /// <para>安全分组提示 ID 列表。</para>
        /// </summary>
        [NameInMap("SecurityGroupHintIds")]
        [Validation(Required=false)]
        public List<string> SecurityGroupHintIds { get; set; }

        /// <summary>
        /// <para>测试子网模式。</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECTED</para>
        /// </summary>
        [NameInMap("TestSubnetMode")]
        [Validation(Required=false)]
        public string TestSubnetMode { get; set; }

    }

}
