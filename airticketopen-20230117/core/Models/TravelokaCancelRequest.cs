// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaCancelRequest : TeaModel {
        [NameInMap("hotelBooking")]
        [Validation(Required=false)]
        public TravelokaCancelRequestHotelBooking HotelBooking { get; set; }
        public class TravelokaCancelRequestHotelBooking : TeaModel {
            [NameInMap("hotelRoomBookingIds")]
            [Validation(Required=false)]
            public List<string> HotelRoomBookingIds { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ON123456</para>
            /// </summary>
            [NameInMap("issuanceId")]
            [Validation(Required=false)]
            public string IssuanceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>U1</para>
            /// </summary>
            [NameInMap("uniqueId")]
            [Validation(Required=false)]
            public string UniqueId { get; set; }

        }

    }

}
