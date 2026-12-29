// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaHotelOperationV2ResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TravelokaHotelOperationV2ResponseBodyData Data { get; set; }
        public class TravelokaHotelOperationV2ResponseBodyData : TeaModel {
            [NameInMap("errors")]
            [Validation(Required=false)]
            public List<TravelokaHotelOperationV2ResponseBodyDataErrors> Errors { get; set; }
            public class TravelokaHotelOperationV2ResponseBodyDataErrors : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>H001</para>
                /// </summary>
                [NameInMap("errorId")]
                [Validation(Required=false)]
                public string ErrorId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>酒店 NOT_EXIST 不存在或无静态数据</para>
                /// </summary>
                [NameInMap("errorMessage")]
                [Validation(Required=false)]
                public string ErrorMessage { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>NOT_FOUND</para>
                /// </summary>
                [NameInMap("errorStatus")]
                [Validation(Required=false)]
                public string ErrorStatus { get; set; }

            }

            [NameInMap("hotels")]
            [Validation(Required=false)]
            public List<TravelokaHotelOperationV2ResponseBodyDataHotels> Hotels { get; set; }
            public class TravelokaHotelOperationV2ResponseBodyDataHotels : TeaModel {
                [NameInMap("property")]
                [Validation(Required=false)]
                public TravelokaHotelOperationV2ResponseBodyDataHotelsProperty Property { get; set; }
                public class TravelokaHotelOperationV2ResponseBodyDataHotelsProperty : TeaModel {
                    [NameInMap("propertyCategorization")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyCategorization PropertyCategorization { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyCategorization : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>HOTEL</para>
                        /// </summary>
                        [NameInMap("propertyType")]
                        [Validation(Required=false)]
                        public string PropertyType { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>4.5</para>
                        /// </summary>
                        [NameInMap("starRating")]
                        [Validation(Required=false)]
                        public double? StarRating { get; set; }

                    }

                    [NameInMap("propertyCheckInOut")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyCheckInOut PropertyCheckInOut { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyCheckInOut : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>14:00</para>
                        /// </summary>
                        [NameInMap("checkInTime")]
                        [Validation(Required=false)]
                        public string CheckInTime { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>12:00</para>
                        /// </summary>
                        [NameInMap("checkOutTime")]
                        [Validation(Required=false)]
                        public string CheckOutTime { get; set; }

                    }

                    [NameInMap("propertyDescription")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyDescription PropertyDescription { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyDescription : TeaModel {
                        [NameInMap("general")]
                        [Validation(Required=false)]
                        public string General { get; set; }

                    }

                    [NameInMap("propertyFacilities")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyFacilities PropertyFacilities { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyFacilities : TeaModel {
                        [NameInMap("facilities")]
                        [Validation(Required=false)]
                        public List<TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyFacilitiesFacilities> Facilities { get; set; }
                        public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyFacilitiesFacilities : TeaModel {
                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>WIFI_ACCESS</para>
                            /// </summary>
                            [NameInMap("facilityType")]
                            [Validation(Required=false)]
                            public string FacilityType { get; set; }

                            [NameInMap("feeInfo")]
                            [Validation(Required=false)]
                            public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyFacilitiesFacilitiesFeeInfo FeeInfo { get; set; }
                            public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyFacilitiesFacilitiesFeeInfo : TeaModel {
                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>true</para>
                                /// </summary>
                                [NameInMap("isFree")]
                                [Validation(Required=false)]
                                public bool? IsFree { get; set; }

                            }

                        }

                    }

                    [NameInMap("propertyImages")]
                    [Validation(Required=false)]
                    public List<TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyImages> PropertyImages { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyImages : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>PRIMARY_IMAGE</para>
                        /// </summary>
                        [NameInMap("caption")]
                        [Validation(Required=false)]
                        public string Caption { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>600</para>
                        /// </summary>
                        [NameInMap("height")]
                        [Validation(Required=false)]
                        public int? Height { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("isActive")]
                        [Validation(Required=false)]
                        public bool? IsActive { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("isMain")]
                        [Validation(Required=false)]
                        public bool? IsMain { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("sort")]
                        [Validation(Required=false)]
                        public int? Sort { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para><a href="https://img.alicdn.com/x.jpg">https://img.alicdn.com/x.jpg</a></para>
                        /// </summary>
                        [NameInMap("url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>800</para>
                        /// </summary>
                        [NameInMap("width")]
                        [Validation(Required=false)]
                        public int? Width { get; set; }

                    }

                    [NameInMap("propertyLocation")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyLocation PropertyLocation { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyLocation : TeaModel {
                        [NameInMap("address")]
                        [Validation(Required=false)]
                        public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyLocationAddress Address { get; set; }
                        public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyLocationAddress : TeaModel {
                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>Jakarta</para>
                            /// </summary>
                            [NameInMap("city")]
                            [Validation(Required=false)]
                            public string City { get; set; }

                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>Indonesia</para>
                            /// </summary>
                            [NameInMap("country")]
                            [Validation(Required=false)]
                            public string Country { get; set; }

                            [NameInMap("line")]
                            [Validation(Required=false)]
                            public List<string> Line { get; set; }

                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>12345</para>
                            /// </summary>
                            [NameInMap("postalCode")]
                            [Validation(Required=false)]
                            public string PostalCode { get; set; }

                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>Jakarta</para>
                            /// </summary>
                            [NameInMap("province")]
                            [Validation(Required=false)]
                            public string Province { get; set; }

                        }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>CN</para>
                        /// </summary>
                        [NameInMap("countryIso")]
                        [Validation(Required=false)]
                        public string CountryIso { get; set; }

                        [NameInMap("geoLocation")]
                        [Validation(Required=false)]
                        public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyLocationGeoLocation GeoLocation { get; set; }
                        public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyLocationGeoLocation : TeaModel {
                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>-6.2</para>
                            /// </summary>
                            [NameInMap("latitude")]
                            [Validation(Required=false)]
                            public double? Latitude { get; set; }

                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>106.8</para>
                            /// </summary>
                            [NameInMap("longitude")]
                            [Validation(Required=false)]
                            public double? Longitude { get; set; }

                        }

                    }

                    [NameInMap("propertyName")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyName PropertyName { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyName : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>Hilton Old Name</para>
                        /// </summary>
                        [NameInMap("formerName")]
                        [Validation(Required=false)]
                        public string FormerName { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>Hilton</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                    }

                    [NameInMap("propertyPaymentMethod")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyPaymentMethod PropertyPaymentMethod { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyPaymentMethod : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>[&quot;PAY_NOW&quot;]</para>
                        /// </summary>
                        [NameInMap("rateTypes")]
                        [Validation(Required=false)]
                        public List<string> RateTypes { get; set; }

                    }

                    [NameInMap("propertyStatistics")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyStatistics PropertyStatistics { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsPropertyPropertyStatistics : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>2020</para>
                        /// </summary>
                        [NameInMap("builtYear")]
                        [Validation(Required=false)]
                        public int? BuiltYear { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>2023</para>
                        /// </summary>
                        [NameInMap("lastRenovatedYear")]
                        [Validation(Required=false)]
                        public int? LastRenovatedYear { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("numFloors")]
                        [Validation(Required=false)]
                        public int? NumFloors { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>200</para>
                        /// </summary>
                        [NameInMap("numRooms")]
                        [Validation(Required=false)]
                        public int? NumRooms { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>H001</para>
                    /// </summary>
                    [NameInMap("providerPropertyId")]
                    [Validation(Required=false)]
                    public string ProviderPropertyId { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>ACTIVE</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

                /// <summary>
                /// <b>Example:</b>
                /// <para>FLIGGY_GLOBAL_HOTEL</para>
                /// </summary>
                [NameInMap("providerId")]
                [Validation(Required=false)]
                public string ProviderId { get; set; }

                [NameInMap("rooms")]
                [Validation(Required=false)]
                public List<TravelokaHotelOperationV2ResponseBodyDataHotelsRooms> Rooms { get; set; }
                public class TravelokaHotelOperationV2ResponseBodyDataHotelsRooms : TeaModel {
                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>H001</para>
                    /// </summary>
                    [NameInMap("providerPropertyId")]
                    [Validation(Required=false)]
                    public string ProviderPropertyId { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>R001</para>
                    /// </summary>
                    [NameInMap("providerRoomId")]
                    [Validation(Required=false)]
                    public string ProviderRoomId { get; set; }

                    [NameInMap("roomDescription")]
                    [Validation(Required=false)]
                    public string RoomDescription { get; set; }

                    [NameInMap("roomFacilities")]
                    [Validation(Required=false)]
                    public List<TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomFacilities> RoomFacilities { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomFacilities : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>AIR_CONDITIONING</para>
                        /// </summary>
                        [NameInMap("facilityType")]
                        [Validation(Required=false)]
                        public string FacilityType { get; set; }

                        [NameInMap("feeInfo")]
                        [Validation(Required=false)]
                        public TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomFacilitiesFeeInfo FeeInfo { get; set; }
                        public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomFacilitiesFeeInfo : TeaModel {
                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("isFree")]
                            [Validation(Required=false)]
                            public bool? IsFree { get; set; }

                        }

                    }

                    [NameInMap("roomImages")]
                    [Validation(Required=false)]
                    public List<TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomImages> RoomImages { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomImages : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>GUEST_ROOM</para>
                        /// </summary>
                        [NameInMap("caption")]
                        [Validation(Required=false)]
                        public string Caption { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("isActive")]
                        [Validation(Required=false)]
                        public bool? IsActive { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("isMain")]
                        [Validation(Required=false)]
                        public bool? IsMain { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("sort")]
                        [Validation(Required=false)]
                        public int? Sort { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para><a href="https://img.alicdn.com/r.jpg">https://img.alicdn.com/r.jpg</a></para>
                        /// </summary>
                        [NameInMap("url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                    [NameInMap("roomLayouts")]
                    [Validation(Required=false)]
                    public List<TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomLayouts> RoomLayouts { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomLayouts : TeaModel {
                        [NameInMap("arrangements")]
                        [Validation(Required=false)]
                        public List<TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomLayoutsArrangements> Arrangements { get; set; }
                        public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomLayoutsArrangements : TeaModel {
                            [NameInMap("beds")]
                            [Validation(Required=false)]
                            public List<TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomLayoutsArrangementsBeds> Beds { get; set; }
                            public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomLayoutsArrangementsBeds : TeaModel {
                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>KING</para>
                                /// </summary>
                                [NameInMap("bedType")]
                                [Validation(Required=false)]
                                public string BedType { get; set; }

                                /// <summary>
                                /// <b>Example:</b>
                                /// <para>1</para>
                                /// </summary>
                                [NameInMap("numBeds")]
                                [Validation(Required=false)]
                                public int? NumBeds { get; set; }

                            }

                        }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>Deluxe King</para>
                    /// </summary>
                    [NameInMap("roomName")]
                    [Validation(Required=false)]
                    public string RoomName { get; set; }

                    [NameInMap("roomOccupancies")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomOccupancies RoomOccupancies { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomOccupancies : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("maxAdultOccupancy")]
                        [Validation(Required=false)]
                        public int? MaxAdultOccupancy { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("maxChildOccupancy")]
                        [Validation(Required=false)]
                        public int? MaxChildOccupancy { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("maxOccupancy")]
                        [Validation(Required=false)]
                        public int? MaxOccupancy { get; set; }

                    }

                    [NameInMap("roomSize")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomSize RoomSize { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomSize : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>22</para>
                        /// </summary>
                        [NameInMap("size")]
                        [Validation(Required=false)]
                        public double? Size { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>SQUARE_METER</para>
                        /// </summary>
                        [NameInMap("unitOfMeasurement")]
                        [Validation(Required=false)]
                        public string UnitOfMeasurement { get; set; }

                    }

                    [NameInMap("roomView")]
                    [Validation(Required=false)]
                    public TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomView RoomView { get; set; }
                    public class TravelokaHotelOperationV2ResponseBodyDataHotelsRoomsRoomView : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("hasWindow")]
                        [Validation(Required=false)]
                        public bool? HasWindow { get; set; }

                        [NameInMap("roomViews")]
                        [Validation(Required=false)]
                        public List<string> RoomViews { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>ACTIVE</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

            }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>CityCodeRequired</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>城市编码不能为空</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>260E4F99-983D-1919-834C-5C42E98E5B2B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        [NameInMap("TracerId")]
        [Validation(Required=false)]
        public string TracerId { get; set; }

    }

}
