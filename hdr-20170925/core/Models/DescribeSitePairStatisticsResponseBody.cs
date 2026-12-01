// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeSitePairStatisticsResponseBody : TeaModel {
        /// <summary>
        /// <para>Status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>Response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Information about the primary site gateway.</para>
        /// </summary>
        [NameInMap("PrimarySiteGatewayInfo")]
        [Validation(Required=false)]
        public DescribeSitePairStatisticsResponseBodyPrimarySiteGatewayInfo PrimarySiteGatewayInfo { get; set; }
        public class DescribeSitePairStatisticsResponseBodyPrimarySiteGatewayInfo : TeaModel {
            /// <summary>
            /// <para>Gateway ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-000bzkmmlwgzptnzsdnh</para>
            /// </summary>
            [NameInMap("GatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para>Timestamp of the last gateway heartbeat.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1642562996</para>
            /// </summary>
            [NameInMap("HeartbeatedTime")]
            [Validation(Required=false)]
            public long? HeartbeatedTime { get; set; }

            /// <summary>
            /// <para>Gateway status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>connected</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>Gateway version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3.7.3</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        [NameInMap("PrimarySiteServers")]
        [Validation(Required=false)]
        public DescribeSitePairStatisticsResponseBodyPrimarySiteServers PrimarySiteServers { get; set; }
        public class DescribeSitePairStatisticsResponseBodyPrimarySiteServers : TeaModel {
            [NameInMap("server")]
            [Validation(Required=false)]
            public List<DescribeSitePairStatisticsResponseBodyPrimarySiteServersServer> Server { get; set; }
            public class DescribeSitePairStatisticsResponseBodyPrimarySiteServersServer : TeaModel {
                [NameInMap("AgentVersion")]
                [Validation(Required=false)]
                public string AgentVersion { get; set; }

                [NameInMap("ConnectionStatus")]
                [Validation(Required=false)]
                public string ConnectionStatus { get; set; }

                [NameInMap("IpAddress")]
                [Validation(Required=false)]
                public string IpAddress { get; set; }

                [NameInMap("ServerId")]
                [Validation(Required=false)]
                public string ServerId { get; set; }

            }

        }

        /// <summary>
        /// <para>Request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C0D9AAEE-8A21-5693-BCBD-8548914E4F3B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Information about the secondary site gateway.</para>
        /// </summary>
        [NameInMap("SecondarySiteGatewayInfo")]
        [Validation(Required=false)]
        public DescribeSitePairStatisticsResponseBodySecondarySiteGatewayInfo SecondarySiteGatewayInfo { get; set; }
        public class DescribeSitePairStatisticsResponseBodySecondarySiteGatewayInfo : TeaModel {
            /// <summary>
            /// <para>Gateway ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-0005qxusucbigzug9wpe</para>
            /// </summary>
            [NameInMap("GatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para>Timestamp of the last gateway heartbeat.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1642562996</para>
            /// </summary>
            [NameInMap("HeartbeatedTime")]
            [Validation(Required=false)]
            public long? HeartbeatedTime { get; set; }

            /// <summary>
            /// <para>Gateway status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>connected</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>Gateway version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3.7.3</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        [NameInMap("SecondarySiteServers")]
        [Validation(Required=false)]
        public DescribeSitePairStatisticsResponseBodySecondarySiteServers SecondarySiteServers { get; set; }
        public class DescribeSitePairStatisticsResponseBodySecondarySiteServers : TeaModel {
            [NameInMap("server")]
            [Validation(Required=false)]
            public List<DescribeSitePairStatisticsResponseBodySecondarySiteServersServer> Server { get; set; }
            public class DescribeSitePairStatisticsResponseBodySecondarySiteServersServer : TeaModel {
                [NameInMap("AgentVersion")]
                [Validation(Required=false)]
                public string AgentVersion { get; set; }

                [NameInMap("ConnectionStatus")]
                [Validation(Required=false)]
                public string ConnectionStatus { get; set; }

                [NameInMap("IpAddress")]
                [Validation(Required=false)]
                public string IpAddress { get; set; }

                [NameInMap("ServerId")]
                [Validation(Required=false)]
                public string ServerId { get; set; }

            }

        }

        /// <summary>
        /// <para>Indicates whether the request succeeded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
