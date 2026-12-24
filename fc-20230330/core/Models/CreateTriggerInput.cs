// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class CreateTriggerInput : TeaModel {
        /// <summary>
        /// <para>The description of the trigger.</para>
        /// 
        /// <b>Example:</b>
        /// <para>trigger for test</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The role required for an event source, such as OSS, to invoke the function.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890:role/fc-test</para>
        /// </summary>
        [NameInMap("invocationRole")]
        [Validation(Required=false)]
        public string InvocationRole { get; set; }

        /// <summary>
        /// <para>The version or alias of the function.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LATEST</para>
        /// </summary>
        [NameInMap("qualifier")]
        [Validation(Required=false)]
        public string Qualifier { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud Resource Name (ARN) of the event source for the trigger.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:oss:cn-shanghai:12345:mybucket</para>
        /// </summary>
        [NameInMap("sourceArn")]
        [Validation(Required=false)]
        public string SourceArn { get; set; }

        /// <summary>
        /// <para>The trigger configuration. The configuration varies based on the trigger type. For specific formats, refer to the following data structures:</para>
        /// <list type="bullet">
        /// <item><description>OSS trigger: Refer to <a href="https://help.aliyun.com/document_detail/2766465.html">OSSTriggerConfig</a>.</description></item>
        /// <item><description>Log Service trigger: Refer to SLSTriggerConfig.</description></item>
        /// <item><description>Time trigger: Refer to <a href="https://help.aliyun.com/document_detail/2754638.html">TimerTriggerConfig</a>.</description></item>
        /// <item><description>HTTP trigger: Refer to <a href="https://help.aliyun.com/document_detail/2766461.html">HTTPTriggerConfig</a>.</description></item>
        /// <item><description>Tablestore trigger: You only need to specify the complete <b>SourceArn</b> parameter. No additional configuration is required. Set this parameter to an empty JSON object {}.</description></item>
        /// <item><description>CDN event trigger: Refer to <a href="https://help.aliyun.com/document_detail/2766462.html">CDNTriggerConfig</a>.</description></item>
        /// <item><description>MNS topic trigger: Refer to <a href="https://help.aliyun.com/document_detail/2766464.html">MNSTopicTriggerConfig</a>.</description></item>
        /// <item><description>EventBridge trigger: Refer to <a href="https://help.aliyun.com/document_detail/2766447.html">EventBridgeTriggerConfig</a>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;events&quot;:[&quot;oss:ObjectCreated:*&quot;],&quot;filter&quot;:{&quot;key&quot;:{&quot;prefix&quot;:&quot;/prefix&quot;,&quot;suffix&quot;:&quot;.zip&quot;}}}</para>
        /// </summary>
        [NameInMap("triggerConfig")]
        [Validation(Required=false)]
        public string TriggerConfig { get; set; }

        /// <summary>
        /// <para>The name of the trigger. The name can contain only letters, digits, underscores (_), and hyphens (-). It cannot start with a digit or a hyphen (-) and must be 1 to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss_create_object_demo</para>
        /// </summary>
        [NameInMap("triggerName")]
        [Validation(Required=false)]
        public string TriggerName { get; set; }

        /// <summary>
        /// <para>The type of the trigger. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>oss</b>: OSS trigger. For more information, see <a href="https://help.aliyun.com/document_detail/2513613.html">OSS trigger overview</a>.</description></item>
        /// <item><description><b>log</b>: Log Service trigger. For more information, see <a href="https://help.aliyun.com/document_detail/2513638.html">Log Service trigger overview</a>.</description></item>
        /// <item><description><b>timer</b>: Time trigger. For more information, see <a href="https://help.aliyun.com/document_detail/2513611.html">Time trigger overview</a>.</description></item>
        /// <item><description><b>http</b>: HTTP trigger. For more information, see <a href="https://help.aliyun.com/document_detail/2513634.html">HTTP trigger overview</a>.</description></item>
        /// <item><description><b>tablestore</b>: Tablestore trigger. For more information, see <a href="https://help.aliyun.com/document_detail/2513640.html">Tablestore trigger overview</a>.</description></item>
        /// <item><description><b>cdn_events</b>: CDN event trigger. For more information, see <a href="https://help.aliyun.com/document_detail/2513636.html">CDN event trigger overview</a>.</description></item>
        /// <item><description><b>mns_topic</b>: MNS topic trigger. For more information, see <a href="https://help.aliyun.com/document_detail/2513641.html">MNS topic trigger overview</a>.</description></item>
        /// <item><description><b>eventbridge</b>: EventBridge trigger.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss</para>
        /// </summary>
        [NameInMap("triggerType")]
        [Validation(Required=false)]
        public string TriggerType { get; set; }

    }

}
