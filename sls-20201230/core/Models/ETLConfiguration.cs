// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ETLConfiguration : TeaModel {
        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The AccessKey ID authorized to read the source Logstore. This parameter is required. Enter an empty string when you use role-based authorization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>W1exxxxxxxxxiEv9QHtuwfkP</para>
        /// </summary>
        [NameInMap("accessKeyId")]
        [Validation(Required=false)]
        [Obsolete]
        public string AccessKeyId { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The AccessKey Secret authorized to read the source Logstore. This parameter is required. Enter an empty string when you use role-based authorization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("accessKeySecret")]
        [Validation(Required=false)]
        [Obsolete]
        public string AccessKeySecret { get; set; }

        /// <summary>
        /// <para>The start timestamp for data transformation, accurate to seconds. This parameter is required. Enter 0 to start consumption from the earliest log received in the source Logstore.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("fromTime")]
        [Validation(Required=false)]
        public long? FromTime { get; set; }

        /// <summary>
        /// <para>The data transformation syntax type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SPL</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The name of the source Logstore.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-logstore</para>
        /// </summary>
        [NameInMap("logstore")]
        [Validation(Required=false)]
        public string Logstore { get; set; }

        /// <summary>
        /// <para>The advanced parameter settings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>config.vpc.vpc_id.test1：vpc-uf6mskb0b****n9yj</para>
        /// </summary>
        [NameInMap("parameters")]
        [Validation(Required=false)]
        public Dictionary<string, object> Parameters { get; set; }

        /// <summary>
        /// <para>The ARN of the role authorized to read the source Logstore.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::13234:role/logtarget</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>The transformation script.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description>| extend key=&quot;value&quot;</description></item>
        /// </list>
        /// </summary>
        [NameInMap("script")]
        [Validation(Required=false)]
        public string Script { get; set; }

        /// <summary>
        /// <para>The list of destinations for transformation results.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("sinks")]
        [Validation(Required=false)]
        public List<ETLConfigurationSink> Sinks { get; set; }

        /// <summary>
        /// <para>The end timestamp for data transformation, accurate to seconds. This parameter is required. Enter 0 to continue consumption until it is manually stopped.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("toTime")]
        [Validation(Required=false)]
        public long? ToTime { get; set; }

    }

}
