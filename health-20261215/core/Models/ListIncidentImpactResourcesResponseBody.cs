// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Health20261215.Models
{
    public class ListIncidentImpactResourcesResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>分页的影响资源列表</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListIncidentImpactResourcesResponseBodyData Data { get; set; }
        public class ListIncidentImpactResourcesResponseBodyData : TeaModel {
            [NameInMap("ApiPagination")]
            [Validation(Required=false)]
            public ListIncidentImpactResourcesResponseBodyDataApiPagination ApiPagination { get; set; }
            public class ListIncidentImpactResourcesResponseBodyDataApiPagination : TeaModel {
                [NameInMap("Limit")]
                [Validation(Required=false)]
                public int? Limit { get; set; }

                [NameInMap("Page")]
                [Validation(Required=false)]
                public int? Page { get; set; }

            }

            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<ListIncidentImpactResourcesResponseBodyDataData> Data { get; set; }
            public class ListIncidentImpactResourcesResponseBodyDataData : TeaModel {
                [NameInMap("Product")]
                [Validation(Required=false)]
                public ListIncidentImpactResourcesResponseBodyDataDataProduct Product { get; set; }
                public class ListIncidentImpactResourcesResponseBodyDataDataProduct : TeaModel {
                    [NameInMap("ProductCode")]
                    [Validation(Required=false)]
                    public string ProductCode { get; set; }

                    [NameInMap("ProductName")]
                    [Validation(Required=false)]
                    public ListIncidentImpactResourcesResponseBodyDataDataProductProductName ProductName { get; set; }
                    public class ListIncidentImpactResourcesResponseBodyDataDataProductProductName : TeaModel {
                        [NameInMap("En")]
                        [Validation(Required=false)]
                        public string En { get; set; }

                        [NameInMap("Zh")]
                        [Validation(Required=false)]
                        public string Zh { get; set; }

                    }

                }

                [NameInMap("Region")]
                [Validation(Required=false)]
                public ListIncidentImpactResourcesResponseBodyDataDataRegion Region { get; set; }
                public class ListIncidentImpactResourcesResponseBodyDataDataRegion : TeaModel {
                    [NameInMap("RegionCode")]
                    [Validation(Required=false)]
                    public string RegionCode { get; set; }

                    [NameInMap("RegionName")]
                    [Validation(Required=false)]
                    public ListIncidentImpactResourcesResponseBodyDataDataRegionRegionName RegionName { get; set; }
                    public class ListIncidentImpactResourcesResponseBodyDataDataRegionRegionName : TeaModel {
                        [NameInMap("En")]
                        [Validation(Required=false)]
                        public string En { get; set; }

                        [NameInMap("Zh")]
                        [Validation(Required=false)]
                        public string Zh { get; set; }

                    }

                }

                [NameInMap("ResourceId")]
                [Validation(Required=false)]
                public string ResourceId { get; set; }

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
