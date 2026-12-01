// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeSummaryResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The number of database servers.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("DbServerCount")]
        [Validation(Required=false)]
        public long? DbServerCount { get; set; }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The replication status statistics information.</para>
        /// </summary>
        [NameInMap("ReplicationDetails")]
        [Validation(Required=false)]
        public DescribeSummaryResponseBodyReplicationDetails ReplicationDetails { get; set; }
        public class DescribeSummaryResponseBodyReplicationDetails : TeaModel {
            [NameInMap("CriticalServers")]
            [Validation(Required=false)]
            public DescribeSummaryResponseBodyReplicationDetailsCriticalServers CriticalServers { get; set; }
            public class DescribeSummaryResponseBodyReplicationDetailsCriticalServers : TeaModel {
                [NameInMap("criticalServer")]
                [Validation(Required=false)]
                public List<DescribeSummaryResponseBodyReplicationDetailsCriticalServersCriticalServer> CriticalServer { get; set; }
                public class DescribeSummaryResponseBodyReplicationDetailsCriticalServersCriticalServer : TeaModel {
                    [NameInMap("ConnectionStatus")]
                    [Validation(Required=false)]
                    public string ConnectionStatus { get; set; }

                    [NameInMap("InstanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    [NameInMap("Rpo")]
                    [Validation(Required=false)]
                    public long? Rpo { get; set; }

                    [NameInMap("ServerId")]
                    [Validation(Required=false)]
                    public string ServerId { get; set; }

                    [NameInMap("SitePairId")]
                    [Validation(Required=false)]
                    public string SitePairId { get; set; }

                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

            }

            [NameInMap("NotApplicableServers")]
            [Validation(Required=false)]
            public DescribeSummaryResponseBodyReplicationDetailsNotApplicableServers NotApplicableServers { get; set; }
            public class DescribeSummaryResponseBodyReplicationDetailsNotApplicableServers : TeaModel {
                [NameInMap("notApplicableServer")]
                [Validation(Required=false)]
                public List<DescribeSummaryResponseBodyReplicationDetailsNotApplicableServersNotApplicableServer> NotApplicableServer { get; set; }
                public class DescribeSummaryResponseBodyReplicationDetailsNotApplicableServersNotApplicableServer : TeaModel {
                    [NameInMap("ConnectionStatus")]
                    [Validation(Required=false)]
                    public string ConnectionStatus { get; set; }

                    [NameInMap("InstanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    [NameInMap("Rpo")]
                    [Validation(Required=false)]
                    public long? Rpo { get; set; }

                    [NameInMap("ServerId")]
                    [Validation(Required=false)]
                    public string ServerId { get; set; }

                    [NameInMap("SitePairId")]
                    [Validation(Required=false)]
                    public string SitePairId { get; set; }

                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

            }

            [NameInMap("WarningServers")]
            [Validation(Required=false)]
            public DescribeSummaryResponseBodyReplicationDetailsWarningServers WarningServers { get; set; }
            public class DescribeSummaryResponseBodyReplicationDetailsWarningServers : TeaModel {
                [NameInMap("warningServer")]
                [Validation(Required=false)]
                public List<DescribeSummaryResponseBodyReplicationDetailsWarningServersWarningServer> WarningServer { get; set; }
                public class DescribeSummaryResponseBodyReplicationDetailsWarningServersWarningServer : TeaModel {
                    [NameInMap("ConnectionStatus")]
                    [Validation(Required=false)]
                    public string ConnectionStatus { get; set; }

                    [NameInMap("InstanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    [NameInMap("Rpo")]
                    [Validation(Required=false)]
                    public long? Rpo { get; set; }

                    [NameInMap("ServerId")]
                    [Validation(Required=false)]
                    public string ServerId { get; set; }

                    [NameInMap("SitePairId")]
                    [Validation(Required=false)]
                    public string SitePairId { get; set; }

                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DE78056B-E82A-52FD-BF5E-F737D8B63845</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of protected servers.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("ServerCount")]
        [Validation(Required=false)]
        public long? ServerCount { get; set; }

        /// <summary>
        /// <para>The number of sites.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("SiteCount")]
        [Validation(Required=false)]
        public long? SiteCount { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of site pairs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalSize")]
        [Validation(Required=false)]
        public long? TotalSize { get; set; }

    }

}
