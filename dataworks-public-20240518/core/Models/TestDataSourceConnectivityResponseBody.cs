// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class TestDataSourceConnectivityResponseBody : TeaModel {
        /// <summary>
        /// <para>The connectivity details.</para>
        /// </summary>
        [NameInMap("Connectivity")]
        [Validation(Required=false)]
        public TestDataSourceConnectivityResponseBodyConnectivity Connectivity { get; set; }
        public class TestDataSourceConnectivityResponseBodyConnectivity : TeaModel {
            /// <summary>
            /// <para>The detailed description when the connectivity test fails. This message is not returned when the connectivity test succeeds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Failed to connect to the database</para>
            /// </summary>
            [NameInMap("ConnectMessage")]
            [Validation(Required=false)]
            public string ConnectMessage { get; set; }

            /// <summary>
            /// <para>The connectivity status after the test. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Connectable: The data source is reachable.</description></item>
            /// <item><description>ConfigError: The network is reachable, but the configuration is incorrect.</description></item>
            /// <item><description>Unreachable: The data source is unreachable.</description></item>
            /// <item><description>Unsupport: Other unsupported scenarios, such as the resource group being initialized.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Connectable</para>
            /// </summary>
            [NameInMap("ConnectState")]
            [Validation(Required=false)]
            public string ConnectState { get; set; }

            /// <summary>
            /// <para>The detailed logs for each stage of the connectivity test.</para>
            /// </summary>
            [NameInMap("DetailLogs")]
            [Validation(Required=false)]
            public List<TestDataSourceConnectivityResponseBodyConnectivityDetailLogs> DetailLogs { get; set; }
            public class TestDataSourceConnectivityResponseBodyConnectivityDetailLogs : TeaModel {
                /// <summary>
                /// <para>The code of the test item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>validate_input_parameters</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The end time of the step. The value is a 13-digit number, such as 1730217604002.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1730217604002</para>
                /// </summary>
                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public long? EndTime { get; set; }

                /// <summary>
                /// <para>The name of the test step.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Validate input parameters</para>
                /// </summary>
                [NameInMap("Message")]
                [Validation(Required=false)]
                public string Message { get; set; }

                /// <summary>
                /// <para>The start time of the step. The value is a 13-digit number, such as 1730217600001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1730217600001</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public long? StartTime { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4CDF7B72-020B-542A-8465-21CFFA81****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
