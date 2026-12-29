// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Health20261215.Models
{
    public class ListIncidentImpactRegionsResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>影响地域列表</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListIncidentImpactRegionsResponseBodyData> Data { get; set; }
        public class ListIncidentImpactRegionsResponseBodyData : TeaModel {
            [NameInMap("RegionCode")]
            [Validation(Required=false)]
            public string RegionCode { get; set; }

            [NameInMap("RegionName")]
            [Validation(Required=false)]
            public ListIncidentImpactRegionsResponseBodyDataRegionName RegionName { get; set; }
            public class ListIncidentImpactRegionsResponseBodyDataRegionName : TeaModel {
                [NameInMap("En")]
                [Validation(Required=false)]
                public string En { get; set; }

                [NameInMap("Zh")]
                [Validation(Required=false)]
                public string Zh { get; set; }

            }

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
