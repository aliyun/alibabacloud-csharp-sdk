// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class ApplyCertificateRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to only precheck the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: sends a check request without creating an instance. The check items include whether the required parameters are specified, the request format, service limits, and ECS inventory. If the check fails, the corresponding error is returned. If the check succeeds, the DryRunOperation error code is returned.</description></item>
        /// <item><description>false: sends a regular request. If the check succeeds, the instance is directly created.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the instance. You must first obtain an instance by subscribing to it in the Alibaba Cloud Management Console, and then invoke the UpdateInstance operation to ensure that all application information of the instance is updated and filled in before you can apply for a certificate by invoking the ApplyCertificate operation. &lt;props=&quot;intl&quot;&gt;You can subscribe to an instance in the <a href="https://common-buy-intl.alibabacloud.com/?commodityCode=cas_intl">Digital Certificate Management Service console</a>.
        /// &lt;props=&quot;china&quot;&gt;You can subscribe to an instance in the <a href="https://common-buy.aliyun.com/?commodityCode=cas_dv_public_cn">Digital Certificate Management Service console</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cas_dv-cn-rp643r82d0i1</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

    }

}
