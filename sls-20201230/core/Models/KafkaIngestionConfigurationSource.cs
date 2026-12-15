// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class KafkaIngestionConfigurationSource : TeaModel {
        /// <summary>
        /// <para>The bootstrap servers.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.1.28:9092</para>
        /// </summary>
        [NameInMap("bootstrapServers")]
        [Validation(Required=false)]
        public string BootstrapServers { get; set; }

        /// <summary>
        /// <para>The communication protocol.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{     &quot;protocol&quot;:&quot;SASL_PLAINTEXT&quot;,      &quot;sasl&quot;:{         &quot;mechanism&quot;:&quot;PLAIN&quot;,         &quot;username&quot;:&quot;用户名&quot;,         &quot;password&quot;:&quot;密码&quot;     } }</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public string Communication { get; set; }

        /// <summary>
        /// <para>The consumer group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>consumer</para>
        /// </summary>
        [NameInMap("consumerGroup")]
        [Validation(Required=false)]
        public string ConsumerGroup { get; set; }

        /// <summary>
        /// <para>The default time source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>system,kafka</para>
        /// </summary>
        [NameInMap("defaultTimeSource")]
        [Validation(Required=false)]
        public string DefaultTimeSource { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the log context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enableSlsContext")]
        [Validation(Required=false)]
        public bool? EnableSlsContext { get; set; }

        /// <summary>
        /// <para>Specifies whether to use VPC NAT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enableVpcNat")]
        [Validation(Required=false)]
        public bool? EnableVpcNat { get; set; }

        /// <summary>
        /// <para>The encoding format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UTF-8</para>
        /// </summary>
        [NameInMap("encoding")]
        [Validation(Required=false)]
        public string Encoding { get; set; }

        /// <summary>
        /// <para>The format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;: &quot;line&quot;}</para>
        /// </summary>
        [NameInMap("format")]
        [Validation(Required=false)]
        public Dictionary<string, object> Format { get; set; }

        /// <summary>
        /// <para>The start position.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>earliest,latest</para>
        /// </summary>
        [NameInMap("fromPosition")]
        [Validation(Required=false)]
        public string FromPosition { get; set; }

        /// <summary>
        /// <para>The private domain resolution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;hostname&quot;: &quot;192.168.1.28&quot;}</para>
        /// </summary>
        [NameInMap("nameResolutions")]
        [Validation(Required=false)]
        public string NameResolutions { get; set; }

        /// <summary>
        /// <para>Specifies whether to parse array elements.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("parseArray")]
        [Validation(Required=false)]
        public bool? ParseArray { get; set; }

        /// <summary>
        /// <para>The write processor ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ingest-processor-1756802123-953901</para>
        /// </summary>
        [NameInMap("processorId")]
        [Validation(Required=false)]
        public string ProcessorId { get; set; }

        /// <summary>
        /// <para>The security groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp1a2b3c4d5e6f7g8h9i</para>
        /// </summary>
        [NameInMap("securityGroups")]
        [Validation(Required=false)]
        public string SecurityGroups { get; set; }

        /// <summary>
        /// <para>The time field.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b>time</b></para>
        /// </summary>
        [NameInMap("timeField")]
        [Validation(Required=false)]
        public string TimeField { get; set; }

        /// <summary>
        /// <para>The time field format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>epoch</para>
        /// </summary>
        [NameInMap("timeFormat")]
        [Validation(Required=false)]
        public string TimeFormat { get; set; }

        /// <summary>
        /// <para>The regular expression for time extraction.</para>
        /// 
        /// <b>Example:</b>
        /// <para>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}</para>
        /// </summary>
        [NameInMap("timePattern")]
        [Validation(Required=false)]
        public string TimePattern { get; set; }

        /// <summary>
        /// <para>The time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>+0800</para>
        /// </summary>
        [NameInMap("timeZone")]
        [Validation(Required=false)]
        public string TimeZone { get; set; }

        /// <summary>
        /// <para>The topic list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>topic1,topic2</para>
        /// </summary>
        [NameInMap("topics")]
        [Validation(Required=false)]
        public string Topics { get; set; }

        /// <summary>
        /// <para>The data format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>text,json</para>
        /// </summary>
        [NameInMap("valueType")]
        [Validation(Required=false)]
        public string ValueType { get; set; }

        /// <summary>
        /// <para>vpcId</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp178xadwc8rhkdby155r</para>
        /// </summary>
        [NameInMap("vpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <para>Vswitch Id</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1a2b3c4d5e6f7g8h9i</para>
        /// </summary>
        [NameInMap("vswitchId")]
        [Validation(Required=false)]
        public string VswitchId { get; set; }

    }

}
