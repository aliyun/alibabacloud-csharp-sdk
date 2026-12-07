// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListDisasterRecoveryAzResponseBody : TeaModel {
        /// <summary>
        /// <para>The query result of the zone-disaster recovery zones for the project.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListDisasterRecoveryAzResponseBodyData Data { get; set; }
        public class ListDisasterRecoveryAzResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of zone-disaster recovery zones configured for the project. Each element corresponds to a zone. This field is omitted in the response if the project has no disaster recovery registration records or if no compute disaster recovery quota is matched.</para>
            /// </summary>
            [NameInMap("disasterRecoveriesAvailableZones")]
            [Validation(Required=false)]
            public List<ListDisasterRecoveryAzResponseBodyDataDisasterRecoveriesAvailableZones> DisasterRecoveriesAvailableZones { get; set; }
            public class ListDisasterRecoveryAzResponseBodyDataDisasterRecoveriesAvailableZones : TeaModel {
                /// <summary>
                /// <para>The ID of the zone corresponding to this entry.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou-h</para>
                /// </summary>
                [NameInMap("availableZone")]
                [Validation(Required=false)]
                public string AvailableZone { get; set; }

                /// <summary>
                /// <para>The amount of data stored in the project. Entries for different zones of the same project return the same project statistics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1048576</para>
                /// </summary>
                [NameInMap("dataSize")]
                [Validation(Required=false)]
                public long? DataSize { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The name of the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo_project</para>
                /// </summary>
                [NameInMap("projectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>The minimum number of compute units (CUs) for this compute quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16</para>
                /// </summary>
                [NameInMap("quota")]
                [Validation(Required=false)]
                public long? Quota { get; set; }

                /// <summary>
                /// <para>The name of the parent quota to which the default compute quota of the project belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo_parent_quota</para>
                /// </summary>
                [NameInMap("quotaName")]
                [Validation(Required=false)]
                public string QuotaName { get; set; }

                /// <summary>
                /// <para>The alias of the default compute quota for the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo_quota</para>
                /// </summary>
                [NameInMap("quotaNickname")]
                [Validation(Required=false)]
                public string QuotaNickname { get; set; }

                /// <summary>
                /// <para>The region. This field is not returned by the current API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The name of the source compute cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo_cluster</para>
                /// </summary>
                [NameInMap("srcCluster")]
                [Validation(Required=false)]
                public string SrcCluster { get; set; }

                /// <summary>
                /// <para>The status of the disaster recovery zone.</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public ListDisasterRecoveryAzResponseBodyDataDisasterRecoveriesAvailableZonesStatus Status { get; set; }
                public class ListDisasterRecoveryAzResponseBodyDataDisasterRecoveriesAvailableZonesStatus : TeaModel {
                    /// <summary>
                    /// <para>The compute disaster recovery status. A value of inuse is returned for the zone where the source cluster resides, and a value of reserved is returned for the zone where the disaster recovery cluster resides. This value is not set for other zones.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>inuse</para>
                    /// </summary>
                    [NameInMap("computeAzStatus")]
                    [Validation(Required=false)]
                    public string ComputeAzStatus { get; set; }

                    /// <summary>
                    /// <para>The storage disaster recovery status. preparing indicates that preparation is in progress, and ready indicates that the zone is ready.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ready</para>
                    /// </summary>
                    [NameInMap("storageAzStatus")]
                    [Validation(Required=false)]
                    public string StorageAzStatus { get; set; }

                }

                /// <summary>
                /// <para>The time when the server generated the status entry for this zone. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1735689600000</para>
                /// </summary>
                [NameInMap("statusModifiedTime")]
                [Validation(Required=false)]
                public long? StatusModifiedTime { get; set; }

                /// <summary>
                /// <para>The number of project tables recorded in the disaster recovery metadata. Entries for different zones of the same project return the same project statistics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("tableCnt")]
                [Validation(Required=false)]
                public long? TableCnt { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code. This parameter is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NO_PERMISSION</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This parameter is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Access denied.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code in the response body. This parameter is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C10A9B2-301D-4D8F-A772-7EC99C000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
