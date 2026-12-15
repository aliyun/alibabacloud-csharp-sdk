// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateLoggingRequest : TeaModel {
        /// <summary>
        /// <para>The list of service log configurations.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("loggingDetails")]
        [Validation(Required=false)]
        public List<CreateLoggingRequestLoggingDetails> LoggingDetails { get; set; }
        public class CreateLoggingRequestLoggingDetails : TeaModel {
            /// <summary>
            /// <para>The name of the Logstore to which this type of service log is saved.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-logstore</para>
            /// </summary>
            [NameInMap("logstore")]
            [Validation(Required=false)]
            public string Logstore { get; set; }

            /// <summary>
            /// <para>The type of the service log. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>consumergroup_log: consumer group latency log</description></item>
            /// <item><description>logtail_alarm: consumer group latency log</description></item>
            /// <item><description>operation_log: Operation logs</description></item>
            /// <item><description>logtail_profile: Logtail collection log</description></item>
            /// <item><description>metering: metering log</description></item>
            /// <item><description>logtail_status: Logtail status log</description></item>
            /// <item><description>scheduled_sql_alert: Scheduled SQL job operational log</description></item>
            /// <item><description>etl_alert: data transformation job operational log</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>consumergroup_log</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The name of the project to which service logs are saved.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-project</para>
        /// </summary>
        [NameInMap("loggingProject")]
        [Validation(Required=false)]
        public string LoggingProject { get; set; }

    }

}
