// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QueryMediaCensorJobDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of content moderation job results.</para>
        /// </summary>
        [NameInMap("MediaCensorJobDetail")]
        [Validation(Required=false)]
        public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetail MediaCensorJobDetail { get; set; }
        public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetail : TeaModel {
            /// <summary>
            /// <para>The audio moderation result.</para>
            /// </summary>
            [NameInMap("AudioCensorResult")]
            [Validation(Required=false)]
            public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailAudioCensorResult AudioCensorResult { get; set; }
            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailAudioCensorResult : TeaModel {
                [NameInMap("AudioDetailResultList")]
                [Validation(Required=false)]
                public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailAudioCensorResultAudioDetailResultList AudioDetailResultList { get; set; }
                public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailAudioCensorResultAudioDetailResultList : TeaModel {
                    [NameInMap("AudioDetailResult")]
                    [Validation(Required=false)]
                    public List<QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailAudioCensorResultAudioDetailResultListAudioDetailResult> AudioDetailResult { get; set; }
                    public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailAudioCensorResultAudioDetailResultListAudioDetailResult : TeaModel {
                        [NameInMap("EndTime")]
                        [Validation(Required=false)]
                        public int? EndTime { get; set; }

                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        [NameInMap("StartTime")]
                        [Validation(Required=false)]
                        public int? StartTime { get; set; }

                        [NameInMap("Text")]
                        [Validation(Required=false)]
                        public string Text { get; set; }

                    }

                }

                /// <summary>
                /// <para>The category of the detection result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>normal</b>: Normal text.</description></item>
                /// <item><description><b>spam</b>: Spam.</description></item>
                /// <item><description><b>ad</b>: Advertisement.</description></item>
                /// <item><description><b>politics</b>: Political content.</description></item>
                /// <item><description><b>terrorism</b>: Terrorism.</description></item>
                /// <item><description><b>abuse</b>: Abuse.</description></item>
                /// <item><description><b>porn</b>: Pornography.</description></item>
                /// <item><description><b>flood</b>: Flooding.</description></item>
                /// <item><description><b>contraband</b>: Contraband.</description></item>
                /// <item><description><b>meaningless</b>: Meaningless.</description></item>
                /// <item><description><b>harmful</b>: Undesirable scene. This includes scenarios such as money worship, fan support, negative emotions, and negative inducement.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>normal</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The moderation suggestion. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>pass</b>: The content passes the moderation.</description></item>
                /// <item><description><b>review</b>: The content requires manual review.</description></item>
                /// <item><description><b>block</b>: The content is blocked.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>pass</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

            }

            /// <summary>
            /// <para>The live comment moderation result.</para>
            /// </summary>
            [NameInMap("BarrageCensorResult")]
            [Validation(Required=false)]
            public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailBarrageCensorResult BarrageCensorResult { get; set; }
            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailBarrageCensorResult : TeaModel {
                /// <summary>
                /// <para>The category of the moderation result. Multiple categories are separated by commas (,). Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>normal</b>: Normal.</description></item>
                /// <item><description><b>spam</b>: Spam.</description></item>
                /// <item><description><b>ad</b>: Advertisement.</description></item>
                /// <item><description><b>politics</b>: Political content.</description></item>
                /// <item><description><b>terrorism</b>: Terrorism.</description></item>
                /// <item><description><b>abuse</b>: Abuse.</description></item>
                /// <item><description><b>porn</b>: Pornography.</description></item>
                /// <item><description><b>flood</b>: Flooding.</description></item>
                /// <item><description><b>contraband</b>: Contraband.</description></item>
                /// <item><description><b>meaningless</b>: Meaningless.</description></item>
                /// <item><description><b>harmful</b>: Undesirable scene. This includes scenarios such as money worship, fan support, negative emotions, and negative inducement.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>normal</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The confidence score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>99.91</para>
                /// </summary>
                [NameInMap("Rate")]
                [Validation(Required=false)]
                public string Rate { get; set; }

                /// <summary>
                /// <para>The moderation scenario. Set the value to <b>antispam</b>, which indicates text anti-spam.</para>
                /// 
                /// <b>Example:</b>
                /// <para>antispam</para>
                /// </summary>
                [NameInMap("Scene")]
                [Validation(Required=false)]
                public string Scene { get; set; }

                /// <summary>
                /// <para>The moderation suggestion. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>pass</b>: The content passes the moderation.</description></item>
                /// <item><description><b>review</b>: The content requires manual review.</description></item>
                /// <item><description><b>block</b>: The content is blocked.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>pass</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

            }

            /// <summary>
            /// <para>The error code returned when the job fails. This parameter is not returned when the job is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InvalidParameter.ResourceNotFound</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            [NameInMap("CoverImageCensorResults")]
            [Validation(Required=false)]
            public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailCoverImageCensorResults CoverImageCensorResults { get; set; }
            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailCoverImageCensorResults : TeaModel {
                [NameInMap("CoverImageCensorResult")]
                [Validation(Required=false)]
                public List<QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailCoverImageCensorResultsCoverImageCensorResult> CoverImageCensorResult { get; set; }
                public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailCoverImageCensorResultsCoverImageCensorResult : TeaModel {
                    [NameInMap("Bucket")]
                    [Validation(Required=false)]
                    public string Bucket { get; set; }

                    [NameInMap("Location")]
                    [Validation(Required=false)]
                    public string Location { get; set; }

                    [NameInMap("Object")]
                    [Validation(Required=false)]
                    public string Object { get; set; }

                    [NameInMap("Results")]
                    [Validation(Required=false)]
                    public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailCoverImageCensorResultsCoverImageCensorResultResults Results { get; set; }
                    public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailCoverImageCensorResultsCoverImageCensorResultResults : TeaModel {
                        [NameInMap("Result")]
                        [Validation(Required=false)]
                        public List<QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailCoverImageCensorResultsCoverImageCensorResultResultsResult> Result { get; set; }
                        public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailCoverImageCensorResultsCoverImageCensorResultResultsResult : TeaModel {
                            [NameInMap("Label")]
                            [Validation(Required=false)]
                            public string Label { get; set; }

                            [NameInMap("Rate")]
                            [Validation(Required=false)]
                            public string Rate { get; set; }

                            [NameInMap("Scene")]
                            [Validation(Required=false)]
                            public string Scene { get; set; }

                            [NameInMap("Suggestion")]
                            [Validation(Required=false)]
                            public string Suggestion { get; set; }

                        }

                    }

                }

            }

            /// <summary>
            /// <para>The creation time. The time is displayed in UTC and follows the ISO 8601 standard in the YYYY-MM-DDTHH:mm:ssZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2018-09-13T16:32:24Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The description moderation result.</para>
            /// </summary>
            [NameInMap("DescCensorResult")]
            [Validation(Required=false)]
            public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailDescCensorResult DescCensorResult { get; set; }
            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailDescCensorResult : TeaModel {
                /// <summary>
                /// <para>The category of the moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>normal</b>: Normal.</description></item>
                /// <item><description><b>spam</b>: Spam.</description></item>
                /// <item><description><b>ad</b>: Advertisement.</description></item>
                /// <item><description><b>politics</b>: Political content.</description></item>
                /// <item><description><b>terrorism</b>: Terrorism.</description></item>
                /// <item><description><b>abuse</b>: Abuse.</description></item>
                /// <item><description><b>porn</b>: Pornography.</description></item>
                /// <item><description><b>flood</b>: Flooding.</description></item>
                /// <item><description><b>contraband</b>: Contraband.</description></item>
                /// <item><description><b>meaningless</b>: Meaningless.</description></item>
                /// <item><description><b>harmful</b>: Undesirable scene. This includes scenarios such as money worship, fan support, negative emotions, and negative inducement.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>normal</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The confidence score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Rate")]
                [Validation(Required=false)]
                public string Rate { get; set; }

                /// <summary>
                /// <para>The moderation scenario. Set the value to <b>antispam</b>, which indicates text anti-spam.</para>
                /// 
                /// <b>Example:</b>
                /// <para>antispam</para>
                /// </summary>
                [NameInMap("Scene")]
                [Validation(Required=false)]
                public string Scene { get; set; }

                /// <summary>
                /// <para>The moderation suggestion. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>pass</b>: The content passes the moderation.</description></item>
                /// <item><description><b>review</b>: The content requires manual review.</description></item>
                /// <item><description><b>block</b>: The content is blocked.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>review</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

            }

            /// <summary>
            /// <para>The completion time in the YYYY-MM-DD format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2018-09-21</para>
            /// </summary>
            [NameInMap("FinishTime")]
            [Validation(Required=false)]
            public string FinishTime { get; set; }

            /// <summary>
            /// <para>The job input.</para>
            /// </summary>
            [NameInMap("Input")]
            [Validation(Required=false)]
            public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailInput Input { get; set; }
            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailInput : TeaModel {
                /// <summary>
                /// <para>The OSS bucket of the input file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bucket-test-in-****</para>
                /// </summary>
                [NameInMap("Bucket")]
                [Validation(Required=false)]
                public string Bucket { get; set; }

                /// <summary>
                /// <para>The OSS location of the input file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss-cn-shanghai</para>
                /// </summary>
                [NameInMap("Location")]
                [Validation(Required=false)]
                public string Location { get; set; }

                /// <summary>
                /// <para>The OSS object of the input file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test/ai/censor/test-****.mp4</para>
                /// </summary>
                [NameInMap("Object")]
                [Validation(Required=false)]
                public string Object { get; set; }

            }

            /// <summary>
            /// <para>The ID of the content moderation job.</para>
            /// 
            /// <b>Example:</b>
            /// <para>f8f166eea7a44e9bb0a4aecf9543****</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The error message returned when the job fails. This parameter is not returned when the job is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The resource operated cannot be found</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The ID of the MPS queue.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c5b30b7c0d0e4a0abde1d5f9e751****</para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

            /// <summary>
            /// <para>The job status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Success</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The overall moderation result of the job. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>pass</b>: The content passes the moderation.</description></item>
            /// <item><description><b>review</b>: The content requires manual review.</description></item>
            /// <item><description><b>block</b>: The content is blocked.</description></item>
            /// </list>
            /// <para>If the moderation result of any category is review, the overall result is review. If the moderation result of any category is block, the overall result is block.</para>
            /// 
            /// <b>Example:</b>
            /// <para>block</para>
            /// </summary>
            [NameInMap("Suggestion")]
            [Validation(Required=false)]
            public string Suggestion { get; set; }

            /// <summary>
            /// <para>The title moderation result.</para>
            /// </summary>
            [NameInMap("TitleCensorResult")]
            [Validation(Required=false)]
            public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailTitleCensorResult TitleCensorResult { get; set; }
            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailTitleCensorResult : TeaModel {
                /// <summary>
                /// <para>The label of the moderation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>normal</b>: Normal.</description></item>
                /// <item><description><b>spam</b>: Spam.</description></item>
                /// <item><description><b>ad</b>: Advertisement.</description></item>
                /// <item><description><b>politics</b>: Political content.</description></item>
                /// <item><description><b>terrorism</b>: Terrorism.</description></item>
                /// <item><description><b>abuse</b>: Abuse.</description></item>
                /// <item><description><b>porn</b>: Pornography.</description></item>
                /// <item><description><b>flood</b>: Flooding.</description></item>
                /// <item><description><b>contraband</b>: Contraband.</description></item>
                /// <item><description><b>meaningless</b>: Meaningless.</description></item>
                /// <item><description><b>harmful</b>: Undesirable scene. This includes scenarios such as money worship, fan support, negative emotions, and negative inducement.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>meaningless</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The confidence score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>99.91</para>
                /// </summary>
                [NameInMap("Rate")]
                [Validation(Required=false)]
                public string Rate { get; set; }

                /// <summary>
                /// <para>The moderation scenario. Set the value to <b>antispam</b>, which indicates text anti-spam.</para>
                /// 
                /// <b>Example:</b>
                /// <para>antispam</para>
                /// </summary>
                [NameInMap("Scene")]
                [Validation(Required=false)]
                public string Scene { get; set; }

                /// <summary>
                /// <para>The moderation suggestion. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>pass</b>: The content passes the moderation.</description></item>
                /// <item><description><b>review</b>: The content requires manual review.</description></item>
                /// <item><description><b>block</b>: The content is blocked.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>block</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

            }

            /// <summary>
            /// <para>The custom user data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example userdata ****</para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

            /// <summary>
            /// <para>The video moderation result.</para>
            /// </summary>
            [NameInMap("VensorCensorResult")]
            [Validation(Required=false)]
            public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResult VensorCensorResult { get; set; }
            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResult : TeaModel {
                [NameInMap("CensorResults")]
                [Validation(Required=false)]
                public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultCensorResults CensorResults { get; set; }
                public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultCensorResults : TeaModel {
                    [NameInMap("CensorResult")]
                    [Validation(Required=false)]
                    public List<QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultCensorResultsCensorResult> CensorResult { get; set; }
                    public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultCensorResultsCensorResult : TeaModel {
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                        [NameInMap("Rate")]
                        [Validation(Required=false)]
                        public string Rate { get; set; }

                        [NameInMap("Scene")]
                        [Validation(Required=false)]
                        public string Scene { get; set; }

                        [NameInMap("Suggestion")]
                        [Validation(Required=false)]
                        public string Suggestion { get; set; }

                    }

                }

                /// <summary>
                /// <para>The token for the next page.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ea04afcca7cd4e80b9ece8fbb251****</para>
                /// </summary>
                [NameInMap("NextPageToken")]
                [Validation(Required=false)]
                public string NextPageToken { get; set; }

                [NameInMap("VideoTimelines")]
                [Validation(Required=false)]
                public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultVideoTimelines VideoTimelines { get; set; }
                public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultVideoTimelines : TeaModel {
                    [NameInMap("VideoTimeline")]
                    [Validation(Required=false)]
                    public List<QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultVideoTimelinesVideoTimeline> VideoTimeline { get; set; }
                    public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultVideoTimelinesVideoTimeline : TeaModel {
                        [NameInMap("CensorResults")]
                        [Validation(Required=false)]
                        public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultVideoTimelinesVideoTimelineCensorResults CensorResults { get; set; }
                        public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultVideoTimelinesVideoTimelineCensorResults : TeaModel {
                            [NameInMap("CensorResult")]
                            [Validation(Required=false)]
                            public List<QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultVideoTimelinesVideoTimelineCensorResultsCensorResult> CensorResult { get; set; }
                            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVensorCensorResultVideoTimelinesVideoTimelineCensorResultsCensorResult : TeaModel {
                                [NameInMap("Label")]
                                [Validation(Required=false)]
                                public string Label { get; set; }

                                [NameInMap("Rate")]
                                [Validation(Required=false)]
                                public string Rate { get; set; }

                                [NameInMap("Scene")]
                                [Validation(Required=false)]
                                public string Scene { get; set; }

                                [NameInMap("Suggestion")]
                                [Validation(Required=false)]
                                public string Suggestion { get; set; }

                            }

                        }

                        [NameInMap("Object")]
                        [Validation(Required=false)]
                        public string Object { get; set; }

                        [NameInMap("Timestamp")]
                        [Validation(Required=false)]
                        public string Timestamp { get; set; }

                    }

                }

            }

            /// <summary>
            /// <para>The video moderation configuration.</para>
            /// </summary>
            [NameInMap("VideoCensorConfig")]
            [Validation(Required=false)]
            public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVideoCensorConfig VideoCensorConfig { get; set; }
            public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVideoCensorConfig : TeaModel {
                /// <summary>
                /// <para>The custom business type. Default value: common.</para>
                /// 
                /// <b>Example:</b>
                /// <para>common</para>
                /// </summary>
                [NameInMap("BizType")]
                [Validation(Required=false)]
                public string BizType { get; set; }

                /// <summary>
                /// <para>The storage path of the video snapshot results.</para>
                /// </summary>
                [NameInMap("OutputFile")]
                [Validation(Required=false)]
                public QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVideoCensorConfigOutputFile OutputFile { get; set; }
                public class QueryMediaCensorJobDetailResponseBodyMediaCensorJobDetailVideoCensorConfigOutputFile : TeaModel {
                    /// <summary>
                    /// <para>The OSS bucket where the snapshot output file is stored.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test-bucket-****</para>
                    /// </summary>
                    [NameInMap("Bucket")]
                    [Validation(Required=false)]
                    public string Bucket { get; set; }

                    /// <summary>
                    /// <para>The OSS location of the data center where the snapshot output OSS bucket resides.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>oss-cn-shanghai</para>
                    /// </summary>
                    [NameInMap("Location")]
                    [Validation(Required=false)]
                    public string Location { get; set; }

                    /// <summary>
                    /// <para>The OSS object of the snapshot output file.</para>
                    /// <remarks>
                    /// <para>In the example, {Count} is a placeholder. The image objects are named in the format of <c>output00001-****.jpg</c>, <c>output00002-****.jpg</c>, and so on.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>output{Count}.jpg</para>
                    /// </summary>
                    [NameInMap("Object")]
                    [Validation(Required=false)]
                    public string Object { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether to moderate the video content. Default value: <b>true</b>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Moderate the video content.</description></item>
                /// <item><description><b>false</b>: Do not moderate the video content.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("VideoCensor")]
                [Validation(Required=false)]
                public string VideoCensor { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B42299E6-F71F-465F-8FE9-4FC2E3D3C2CA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
