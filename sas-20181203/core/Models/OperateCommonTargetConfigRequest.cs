// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class OperateCommonTargetConfigRequest : TeaModel {
        /// <summary>
        /// <para>The target type of the image switch. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>repoName</b>: the name of the repository</description></item>
        /// <item><description><b>repoNamespace</b>: the namespace of the repository</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>repoName</para>
        /// </summary>
        [NameInMap("FieldName")]
        [Validation(Required=false)]
        public string FieldName { get; set; }

        /// <summary>
        /// <para>The name of the repository or the namespace of the repository.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cafcmc-dev</para>
        /// </summary>
        [NameInMap("FieldValue")]
        [Validation(Required=false)]
        public string FieldValue { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1766185894104675</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The source IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>182.92.XXX.XXX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

        /// <summary>
        /// <para>The parameters for configuring proactive defense for the server. This includes the following parameters:</para>
        /// <list type="bullet">
        /// <item><description><b>targetType</b>: the dimension of the defense configuration. Currently, only the UUID dimension is supported. Set the value to <b>uuid</b>.</description></item>
        /// <item><description><b>target</b>: the UUID of the server for which you want to configure the defense settings.</description></item>
        /// <item><description><b>flag</b>: specifies whether to enable or disable proactive defense for the server. Set the value to <b>add</b> to enable the feature or <b>del</b> to disable the feature.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///       {
        ///             &quot;targetType&quot;: &quot;uuid&quot;,
        ///             &quot;target&quot;: &quot;f329a044-6a2f-49a0-9d33-352f6c1d****&quot;,
        ///             &quot;flag&quot;: &quot;del&quot;
        ///       }
        /// ]</para>
        /// </summary>
        [NameInMap("TargetOperations")]
        [Validation(Required=false)]
        public string TargetOperations { get; set; }

        /// <summary>
        /// <para>The target asset type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>uuid</b>: the UUID of the server</description></item>
        /// <item><description><b>Cluster</b>: the ID of the cluster</description></item>
        /// <item><description><b>image_repo</b>: the name of the image repository</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>uuid</para>
        /// </summary>
        [NameInMap("TargetType")]
        [Validation(Required=false)]
        public string TargetType { get; set; }

        /// <summary>
        /// <para>The switch type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>alidetect-scan-enable</b>: local file detection performed only locally</description></item>
        /// <item><description><b>ACTION-TRIAL-PERMISSION</b>: ActionTrail data delivery</description></item>
        /// <item><description><b>alidetect</b>: local file detection engine</description></item>
        /// <item><description><b>container_prevent_escape</b>: container escape prevention</description></item>
        /// <item><description><b>image_repo</b>: image repository scanning</description></item>
        /// <item><description><b>proc_filter_switch</b>: log filtering</description></item>
        /// <item><description><b>agentless</b>: agentless detection</description></item>
        /// <item><description><b>rasp</b>: application protection</description></item>
        /// <item><description><b>sensitiveFile</b>: sensitive information scanning</description></item>
        /// <item><description><b>aliscriptengine</b>: deep detection engine</description></item>
        /// <item><description><b>containerNetwork</b>: container visualization</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alidetect</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
