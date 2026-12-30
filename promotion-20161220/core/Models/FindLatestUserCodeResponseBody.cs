// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Promotion20161220.Models
{
    public class FindLatestUserCodeResponseBody : TeaModel {
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        [NameInMap("data")]
        [Validation(Required=false)]
        public FindLatestUserCodeResponseBodyData Data { get; set; }
        public class FindLatestUserCodeResponseBodyData : TeaModel {
            [NameInMap("PromotionCode")]
            [Validation(Required=false)]
            public List<FindLatestUserCodeResponseBodyDataPromotionCode> PromotionCode { get; set; }
            public class FindLatestUserCodeResponseBodyDataPromotionCode : TeaModel {
                [NameInMap("activityCode")]
                [Validation(Required=false)]
                public string ActivityCode { get; set; }

                [NameInMap("effectiveTime")]
                [Validation(Required=false)]
                public string EffectiveTime { get; set; }

                [NameInMap("expireTime")]
                [Validation(Required=false)]
                public string ExpireTime { get; set; }

                [NameInMap("id")]
                [Validation(Required=false)]
                public int? Id { get; set; }

                [NameInMap("niche")]
                [Validation(Required=false)]
                public int? Niche { get; set; }

                [NameInMap("ownerHid")]
                [Validation(Required=false)]
                public long? OwnerHid { get; set; }

                [NameInMap("ownerId")]
                [Validation(Required=false)]
                public long? OwnerId { get; set; }

                [NameInMap("promotionCode")]
                [Validation(Required=false)]
                public string PromotionCode { get; set; }

                [NameInMap("restrictAllUser")]
                [Validation(Required=false)]
                public int? RestrictAllUser { get; set; }

                [NameInMap("restrictSingleUser")]
                [Validation(Required=false)]
                public int? RestrictSingleUser { get; set; }

                [NameInMap("suitableCrow")]
                [Validation(Required=false)]
                public int? SuitableCrow { get; set; }

            }

        }

        [NameInMap("msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

    }

}
