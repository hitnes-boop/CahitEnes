using CahitEnes.Business.Abstract;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.EntityFramework;
using CahitEnes.DTO.Concrete;
using CahitEnes.DTO.Validators;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.Business.Concrete
{
    public class MessageService : ServiceBase<Message, MessageDto>
    {
        // Interface new'lenmez; onu uygulayan EfMessageDAL sınıfı new'lenir
        public MessageService() : this(new EfMessageDAL())
        {
        }

        public MessageService(IMessageDAL repository) : base(repository, new MessageValidator())
        {
        }

        // Yönetici mesajı okuduğunda işaretlenir
        public void MarkRead(int id)
        {
            var message = Repository.Get(x => x.Id == id);
            if (message == null)
                return;

            message.IsRead = true;
            Repository.Update(message);
        }

        protected override int GetId(MessageDto dto)
        {
            return dto.Id;
        }

        protected override MessageDto ToDto(Message entity)
        {
            return new MessageDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Subject = entity.Subject,
                Content = entity.Content,
                IsRead = entity.IsRead,
                CreatedDate = entity.CreatedDate
            };
        }

        protected override void ToEntity(MessageDto dto, Message entity)
        {
            entity.Name = dto.Name;
            entity.Email = dto.Email;
            entity.Subject = dto.Subject;
            entity.Content = dto.Content;
            entity.IsRead = dto.IsRead;
            entity.CreatedDate = dto.CreatedDate;
        }
    }
}
