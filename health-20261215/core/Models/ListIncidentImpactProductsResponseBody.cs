// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Health20261215.Models
{
    public class ListIncidentImpactProductsResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>影响产品列表</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListIncidentImpactProductsResponseBodyData> Data { get; set; }
        public class ListIncidentImpactProductsResponseBodyData : TeaModel {
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            [NameInMap("ProductName")]
            [Validation(Required=false)]
            public ListIncidentImpactProductsResponseBodyDataProductName ProductName { get; set; }
            public class ListIncidentImpactProductsResponseBodyDataProductName : TeaModel {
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
