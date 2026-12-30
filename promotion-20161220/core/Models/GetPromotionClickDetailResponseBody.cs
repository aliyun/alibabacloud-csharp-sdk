// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Promotion20161220.Models
{
    public class GetPromotionClickDetailResponseBody : TeaModel {
        [NameInMap("clickKey")]
        [Validation(Required=false)]
        public int? ClickKey { get; set; }

        [NameInMap("clickType")]
        [Validation(Required=false)]
        public int? ClickType { get; set; }

        [NameInMap("clickUrl")]
        [Validation(Required=false)]
        public string ClickUrl { get; set; }

        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        [NameInMap("eventName")]
        [Validation(Required=false)]
        public string EventName { get; set; }

        [NameInMap("id")]
        [Validation(Required=false)]
        public int? Id { get; set; }

        [NameInMap("media")]
        [Validation(Required=false)]
        public string Media { get; set; }

        [NameInMap("mediaType")]
        [Validation(Required=false)]
        public string MediaType { get; set; }

        [NameInMap("msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        [NameInMap("niche")]
        [Validation(Required=false)]
        public string Niche { get; set; }

    }

}
