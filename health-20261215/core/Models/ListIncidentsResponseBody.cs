// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Health20261215.Models
{
    public class ListIncidentsResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>分页的服务事件列表</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListIncidentsResponseBodyData Data { get; set; }
        public class ListIncidentsResponseBodyData : TeaModel {
            [NameInMap("ApiPagination")]
            [Validation(Required=false)]
            public ListIncidentsResponseBodyDataApiPagination ApiPagination { get; set; }
            public class ListIncidentsResponseBodyDataApiPagination : TeaModel {
                [NameInMap("Limit")]
                [Validation(Required=false)]
                public int? Limit { get; set; }

                [NameInMap("Page")]
                [Validation(Required=false)]
                public int? Page { get; set; }

            }

            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<ListIncidentsResponseBodyDataData> Data { get; set; }
            public class ListIncidentsResponseBodyDataData : TeaModel {
                [NameInMap("GmtCreateTimeStamp")]
                [Validation(Required=false)]
                public long? GmtCreateTimeStamp { get; set; }

                [NameInMap("ImpactProducts")]
                [Validation(Required=false)]
                public List<ListIncidentsResponseBodyDataDataImpactProducts> ImpactProducts { get; set; }
                public class ListIncidentsResponseBodyDataDataImpactProducts : TeaModel {
                    [NameInMap("ProductCode")]
                    [Validation(Required=false)]
                    public string ProductCode { get; set; }

                    [NameInMap("ProductName")]
                    [Validation(Required=false)]
                    public ListIncidentsResponseBodyDataDataImpactProductsProductName ProductName { get; set; }
                    public class ListIncidentsResponseBodyDataDataImpactProductsProductName : TeaModel {
                        [NameInMap("En")]
                        [Validation(Required=false)]
                        public string En { get; set; }

                        [NameInMap("Zh")]
                        [Validation(Required=false)]
                        public string Zh { get; set; }

                    }

                }

                [NameInMap("ImpactRegions")]
                [Validation(Required=false)]
                public List<ListIncidentsResponseBodyDataDataImpactRegions> ImpactRegions { get; set; }
                public class ListIncidentsResponseBodyDataDataImpactRegions : TeaModel {
                    [NameInMap("RegionCode")]
                    [Validation(Required=false)]
                    public string RegionCode { get; set; }

                    [NameInMap("RegionName")]
                    [Validation(Required=false)]
                    public ListIncidentsResponseBodyDataDataImpactRegionsRegionName RegionName { get; set; }
                    public class ListIncidentsResponseBodyDataDataImpactRegionsRegionName : TeaModel {
                        [NameInMap("En")]
                        [Validation(Required=false)]
                        public string En { get; set; }

                        [NameInMap("Zh")]
                        [Validation(Required=false)]
                        public string Zh { get; set; }

                    }

                }

                [NameInMap("LastUpdateTimeStamp")]
                [Validation(Required=false)]
                public long? LastUpdateTimeStamp { get; set; }

                /// <summary>
                /// <para>事件类型，service_failure为服务异常</para>
                /// </summary>
                [NameInMap("PhdType")]
                [Validation(Required=false)]
                public string PhdType { get; set; }

                [NameInMap("StartTimeStamp")]
                [Validation(Required=false)]
                public long? StartTimeStamp { get; set; }

                /// <summary>
                /// <para>状态，1处理中，2已完成</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                [NameInMap("Title")]
                [Validation(Required=false)]
                public ListIncidentsResponseBodyDataDataTitle Title { get; set; }
                public class ListIncidentsResponseBodyDataDataTitle : TeaModel {
                    [NameInMap("En")]
                    [Validation(Required=false)]
                    public string En { get; set; }

                    [NameInMap("Zh")]
                    [Validation(Required=false)]
                    public string Zh { get; set; }

                }

                /// <summary>
                /// <para>事件单号</para>
                /// </summary>
                [NameInMap("Vid")]
                [Validation(Required=false)]
                public string Vid { get; set; }

            }

            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

        }

        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
